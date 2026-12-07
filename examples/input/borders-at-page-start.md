---
title: Borders at the start of a page
theme: madx
---

# About this document
Figures (images and tables with a caption) and callouts that start directly at the top of a page used to lose their top border in the PDF: the background of the page header covered the first pixels of the page content. Every following page starts with one of these elements (figures, callouts, images, tables, code blocks, blockquotes and diagrams), so each must be fully visible, including the top border and its rounded corners.

The `madx` theme is used because its figure border is dark and easy to see. The same problem existed in all themes.

Figures and callouts must also have the same space inside the border at the bottom as at the top, even when they end with a table or a list (see the callout with a list and the last page with a caption above a table).

---

Some text without any borders to act as a comparison.

---

^^^
![Small Image](test-small.jpg)
^^^ Figure 1: An image with a caption, directly at the top of the page

---

^^^
| Kit     | Analysis       | Samples |
|---------|----------------|--------:|
| Kit A   | Allergy panel  |      24 |
| Kit B   | Food panel     |      48 |
| Kit C   | Inhalant panel |      96 |
^^^ Table 1: A table with the caption below it

---

{{!}} A `{{!}}` callout, directly at the top of the page.

{{?}} A `{{?}}` callout, for comparison in the middle of the page.

---

{{?}} A `{{?}}` callout, directly at the top of the page.

---

{{!!}} A `{{!!}}` callout, directly at the top of the page.

---

> [!NOTE]
> A GitHub style `[!NOTE]` callout, directly at the top of the page.

---

> [!WARNING]
> A GitHub style `[!WARNING]` callout, directly at the top of the page.

---

> [!TIP]
> A GitHub style callout with more than one paragraph, directly at the top of the page.
>
> - It ends with a list.
> - The space below the list must be the same as above the first paragraph.

---

![Small Image](test-small.jpg)

An image without a caption, directly at the top of the page.

---

| Kit     | Analysis       | Samples |
|---------|----------------|--------:|
| Kit A   | Allergy panel  |      24 |
| Kit B   | Food panel     |      48 |

A table without a caption, directly at the top of the page.

---

```csharp
// a code block, directly at the top of the page
var figure = new Figure("Table 1");
```

---

> A blockquote, directly at the top of the page.

---

```mermaid
graph LR
    A[Markdown] --> B[HTML]
    B --> C[PDF]
```

A Mermaid diagram, directly at the top of the page.

---

^^^ Table 2: A table with the caption above it
| Kit     | Analysis       | Samples |
|---------|----------------|--------:|
| Kit A   | Allergy panel  |      24 |
| Kit B   | Food panel     |      48 |
| Kit C   | Inhalant panel |      96 |
^^^

The space between the last row of the table and the bottom border must be the same as the space between the top border and the caption.
