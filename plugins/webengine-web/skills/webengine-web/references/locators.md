<!--
Canonical source: plugins/_shared/locator-best-practices.md
Do not edit the copies under plugins/*/skills/*/references/locators.md.
Run scripts/sync-plugin-locators.ps1 after editing this file.
-->

# WebEngine locator best practices

This guide is shared by the WebEngine CLI, WebEngine Web MCP, and WebEngine
Mobile MCP skills. It describes the same locator model from three surfaces:
the CLI, MCP tools, and generated C# code.

## 1. The model in one paragraph

A WebEngine locator is a **description**, not a selector string. You set one or
more properties on `WebElementDescription` (web) or `AppElementDescription`
(mobile). When you set several properties, WebEngine requires **all of them to
match** (intersection / AND). It does **not** try them in order. The priority
lists below tell you which property to choose first when you need one stable
locator; they are not fallback chains.

This is the most common source of locator bugs:

```csharp
// WRONG: this is not "try id, then xpath".
// Both properties must match, so a renamed id breaks the locator.
new WebElementDescription(driver)
{
    Id = "continue",
    XPath = "//button[text()='Continue']"
};
```

## 2. Surface availability

| Surface | Web | Mobile |
|---|---|---|
| CLI (`webengine`) | Available | Available (`webengine mobile ...`) |
| MCP (`AxaFrance.WebEngine.Mcp`) | `--profile web` | `--profile mobile` |
| C# | `WebElementDescription` | `AppElementDescription` |

The CLI mobile flags in this guide map to the `webengine mobile` command family,
which is available on the daemon. Prefer `webengine -c "mobile ..."` for agents
that cannot keep a shell process open.

## 3. Web locators (`WebElementDescription`)

Properties: `Id`, `Name`, `TagName`, `InnerText`, `LinkText`, `ClassName`,
`Attributes`, `CssSelector`, `XPath`, `ShadowRoot`.

- All non-null properties are intersected.
- `InnerText` filters the current candidate set; when used alone it becomes an
  exact-text XPath.
- `Attributes` is a list of `HtmlAttribute(name, value)` and is intersected
  with the other properties.
- `ClassName` accepts multiple space-separated classes.
- `ShadowRoot` changes the search context. Inside a shadow root, use
  `CssSelector`.
- MCP `Ref` is a surface-only shortcut. When set, it overrides every other
  field and locates `[data-mcp-ref='<number>']`.

### Web preference order

1. `Ref` from the latest snapshot (MCP/CLI only; ephemeral)
2. `Id`
3. `Name`
4. Stable test attribute (`data-testid`, `data-test`, `data-qa`) via
   `Attributes` (C#/MCP) or `CssSelector` (CLI escape hatch)
5. `AriaLabel` (MCP) or `Attributes = [new HtmlAttribute("aria-label", ...)]`
6. `TagName` + `InnerText`
7. `LinkText` (anchors only)
8. `ClassName` (semantic, stable classes only)
9. `CssSelector`
10. `XPath` (last resort; never absolute)

## 4. Mobile locators (`AppElementDescription`)

Properties: `Id`, `AccessbilityId` (spelled `AccessibilityId` in MCP/CLI),
`Name`, `ContentDescription`, `Text`, `ClassName`, `XPath`, plus exclusive
native selectors.

- `Id`, `AccessibilityId`, `Name`, `ContentDescription`, `Text`, `ClassName`,
  and `XPath` are intersected.
- `ContentDescription` takes precedence over `Name`: if both are set, `Name` is
  ignored.
- **Exclusive native selectors** ignore every other property. Code order:
  `IosClassChain` -> `IosPredicate` -> `UIAutomatorSelector` ->
  `AndroidDataMatcher` -> `ImageLocator`. Set only one.
- `Text` is exact. Combine it with `ClassName` when the same label appears more
  than once.
- Use the exact `resource-id` value from the source. The UiAutomator2 driver can
  also add the app package to an unprefixed id, but the full value is clearer.

### Mobile preference order

1. `AccessibilityId` - cross-platform; `content-desc` on Android,
   `accessibilityLabel` on iOS
2. `Id` - Android `resource-id`; iOS identifier
3. `ContentDescription` / `Name` - when an accessibility id is absent
4. `UIAutomatorSelector` (Android) / `IosClassChain` or `IosPredicate` (iOS)
5. `Text` + `ClassName`
6. `ClassName`
7. `XPath` (last resort)
8. `AndroidDataMatcher` (Espresso-specific) or `ImageLocator` (requires the
   Appium image plugin)

## 5. Same locator, three surfaces

### Web

| Intent | HTML | MCP `ElementDescriptor` | CLI flag | C# `WebElementDescription` |
|---|---|---|---|---|
| id | `<input id="email">` | `{ "Id": "email" }` | `--id email` | `Id = "email"` |
| name | `<input name="phone">` | `{ "Name": "phone" }` | `--name phone` | `Name = "phone"` |
| test id | `<button data-testid="submit">` | `{ "Attributes": [{ "Name": "data-testid", "Value": "submit" }] }` | `--selector "[data-testid='submit']"` | `Attributes = new[] { new HtmlAttribute("data-testid", "submit") }` |
| aria-label | `<div aria-label="menu">` | `{ "AriaLabel": "menu" }` | `--aria-label menu` | `Attributes = new[] { new HtmlAttribute("aria-label", "menu") }` |
| text | `<button>Continue</button>` | `{ "TagName": "button", "InnerText": "Continue" }` | `--tag button --element-text Continue` | `TagName = "button", InnerText = "Continue"` |
| link | `<a>Legal notices</a>` | `{ "LinkText": "Legal notices" }` | `--link-text "Legal notices"` | `LinkText = "Legal notices"` |
| class | `<button class="btn btn-primary">` | `{ "ClassName": "btn-primary" }` | `--class btn-primary` | `ClassName = "btn-primary"` |
| css | - | `{ "CssSelector": "#main .card" }` | `--selector "#main .card"` | `CssSelector = "#main .card"` |
| xpath | - | `{ "XPath": "//button[@type='submit']" }` | `--xpath "//button[@type='submit']"` | `XPath = "//button[@type='submit']"` |
| ref | snapshot `ref=3` | `{ "Ref": "3" }` | `--ref ref=3` | Do not emit; use a stable descriptor |
| index | - | `{ "Index": 2 }` | `--index 2` | `FindElements()[2]` only when intentional |

Note the ref difference: MCP takes the **number only** (`"3"`), while the CLI
takes the **whole token** (`ref=3`). The MCP tool builds
`[data-mcp-ref='3']`; passing `"ref=3"` would search for the wrong value.

### Mobile

| Intent | Snapshot / source | MCP `AppElementDescriptor` | CLI flag | C# `AppElementDescription` |
|---|---|---|---|---|
| accessibility id | `content-desc="login_button"` | `{ "AccessibilityId": "login_button" }` | `--accessibility-id login_button` | `AccessbilityId = "login_button"` |
| resource id | `resource-id="com.app:id/email"` | `{ "Id": "com.app:id/email" }` | `--id com.app:id/email` or `--resource-id ...` | `Id = "com.app:id/email"` |
| text + class | `text="Sign in"` + `class="android.widget.Button"` | `{ "Text": "Sign in", "ClassName": "android.widget.Button" }` | `--element-text "Sign in" --class android.widget.Button` | `Text = "Sign in", ClassName = "android.widget.Button"` |
| content description | `content-desc="menu"` | `{ "ContentDescription": "menu" }` | `--content-desc menu` | `ContentDescription = "menu"` |
| Android native | - | `{ "UIAutomatorSelector": "new UiSelector().text(\"Email\")" }` | `--uiautomator "..."` | `UIAutomatorSelector = "..."` |
| Android data matcher | - | `{ "AndroidDataMatcher": "..." }` | `--android-data-matcher "..."` | `AndroidDataMatcher = "..."` |
| iOS class chain | - | ``{ "IosClassChain": "**/XCUIElementTypeButton[`label == 'Login'`]" }`` | `--ios-class-chain "..."` | `IosClassChain = "..."` |
| iOS predicate | - | `{ "IosPredicate": "label == 'Login' AND type == 'XCUIElementTypeButton'" }` | `--ios-predicate "..."` | `IosPredicate = "..."` |
| image | - | `{ "ImageLocator": "..." }` | `--image "..."` | `ImageLocator = "..."` |
| index | - | `{ "Index": 1 }` | `--index 1` | `FindElements()[1]` only when intentional |

## 6. Combination examples

### Web: AND, not fallback

Given:

```html
<button id="continue" class="btn btn-primary" data-testid="continue">Continue</button>
```

Good - one stable attribute:

```csharp
new WebElementDescription(driver)
{
    Attributes = new[] { new HtmlAttribute("data-testid", "continue") }
};
```

Good - combine when the first attribute is not unique:

```csharp
new WebElementDescription(driver)
{
    TagName = "button",
    ClassName = "btn-primary",
    InnerText = "Continue"
};
```

MCP:

```json
{ "TagName": "button", "ClassName": "btn-primary", "InnerText": "Continue" }
```

CLI:

```text
webengine -c "web click --session <id> --tag button --class btn-primary --element-text Continue"
```

### Mobile: AND and exclusive selectors

```csharp
new AppElementDescription(driver)
{
    ClassName = "android.widget.Button",
    Text = "Sign in"
};
```

Both must match.

```csharp
new AppElementDescription(driver)
{
    IosClassChain = "**/XCUIElementTypeButton[`label == 'Login'`]",
    Id = "login" // ignored
};
```

Only the class chain is used. Remove the other properties so the intent is
clear.

## 7. Locator selection protocol

1. Inspect first (`web inspect`, `get_accessibility_snapshot`, or
   `get_page_source_chunk`).
2. Choose the most stable unique attribute from the preference order.
3. If it matches several elements, add one more stable attribute (AND). Do not
   reach for `Index` first.
4. If the element is inside an iframe, shadow root, or WebView, switch to the
   right context first. Mobile context switching is not exposed by MCP yet;
   report the blocker if the element is in a WebView.
5. Act once, then re-inspect after navigation, DOM/screen mutation, or a failed
   action.
6. For generated code, convert the resolved element tag to a
   `WebElementDescription` / `AppElementDescription`. Never emit a snapshot
   `Ref`.
7. Verify the generated descriptor against a second inspection before
   committing it.

## 8. Ref rules

- MCP web: the snapshot prints `ref=3`. Pass only the number:
  `{ "Ref": "3" }`.
- CLI web: the snapshot prints `ref=3`. Pass the whole token:
  `--ref ref=3`.
- Refs are invalid after any action that mutates the page. Re-inspect before
  using a new ref.
- Refs are surface-only. Do not put them in PageModels, generated tests, or bug
  reports as locators.
- Mobile has no refs today. Use `AppElementDescriptor` properties.

## 9. Anti-patterns

- Treating a priority list as a fallback chain. WebEngine intersects
  properties; it does not try them one by one.
- Setting `Id` and `XPath` "just in case". One stale property makes the whole
  locator fail.
- Absolute XPath (`/html/body/div[3]/...`).
- Generated ids (`:r1:`, `react-...`, GUIDs), styling classes (`col-3`,
  `mt-4`), or positional classes.
- Visible text that changes with locale, A/B tests, or data.
- `Index` as the primary disambiguator.
- Using `Name` and `ContentDescription` together on mobile;
  `ContentDescription` wins and `Name` is ignored.
- Mixing web and mobile descriptors.
- Using a snapshot `Ref` in generated code.

## 10. Troubleshooting

| Symptom | Check | Fix |
|---|---|---|
| No element | Exact attribute value, case, whitespace; current context (iframe/shadow/WebView); element visible | Correct the descriptor; switch context; scroll or wait |
| Multiple elements | Which property is non-unique | Add one stable attribute (AND), or use `Index` intentionally |
| Stale ref | Page re-rendered after an action | Re-inspect and use the new ref |
| Found but not interactable | Overlay, keyboard, off-screen | Dismiss overlay, hide keyboard, scroll into view |
| Mobile element missing from snapshot | Custom view/class filtered | Use `get_page_source_chunk`; report if still missing |
| iOS locator fails | `label` vs `name` vs `type` | Prefer `IosClassChain`/`IosPredicate`; verify with source |
| Android locator fails | `resource-id` format; `content-desc` vs `text` | Use the exact source value; try `UIAutomatorSelector` |

## 11. Codegen checklist

- [ ] Descriptor uses a stable attribute, not a ref.
- [ ] Multiple properties are intentional AND conditions.
- [ ] No absolute XPath or generated id.
- [ ] `Index` is absent or documented.
- [ ] Mobile native selector is the only locator set.
- [ ] Descriptor lives in a PageModel, not inline in a test.
- [ ] Descriptor was verified against a fresh inspection.
