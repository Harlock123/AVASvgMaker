# AVASvgMaker

A Visio-style diagram editor built with **Avalonia UI** and **.NET 10**. Drag shapes from a
stencil toolbox onto a page-like canvas, label them, wire them together with connectors that
route themselves around whatever is in the way - and around each other - and spread the work
over as many pages as it needs. Export it as SVG or PDF for a printer, or as a picture for
anything else - and read Visio drawings, SVG and Mermaid flowcharts back in, so a diagram
somebody else made is one you can edit.

![AVASvgMaker](Images/overview.png)

**AI built in.** Ask the AI Chat (`F12`) to *"examine src/orders.py and flowchart it for me"* and it reads the file,
works out its control flow, draws the flowchart, looks at it and tidies it, while you watch, with every step one
`Ctrl+Z`. It runs on Claude, on a model on your own computer or network (Ollama, LM Studio, llama.cpp, vLLM, no key
needed), or on OpenAI and other cloud services. AVASvgMaker is also an MCP server, so agents such as Claude Code can
draw in the open window or on drawings of their own. See [AI: the chat and agents](#ai-the-chat-and-agents).

![The AI Chat having read a Python file and drawn its flowchart on a new page, with the tool calls it made, the picture it checked and Undo this reply](Images/AVASvgMaker-ai-chat.png)

Built in the same style as AVALander - no MVVM framework, just custom `Control` subclasses
that render themselves.

## Download

**[Latest release](https://github.com/Harlock123/AVASvgMaker/releases/latest)** - one
self-contained executable per platform. Nothing to install: the .NET runtime and Avalonia's
native libraries are inside the file.

Every version, with what changed in each, is on the
**[releases page](https://github.com/Harlock123/AVASvgMaker/releases)**.

**[USERGUIDE.pdf](USERGUIDE.pdf)** is the guide to using the thing - the window, the tools and
what each does - without any of the how-it-works below.

| Platform | Download |
|---|---|
| Windows, Intel and AMD | `AVASvgMaker-`*`version`*`-win-x64.zip` |
| Windows on ARM | `AVASvgMaker-`*`version`*`-win-arm64.zip` |
| macOS, Apple silicon | `AVASvgMaker-`*`version`*`-osx-arm64.tar.gz` |
| macOS, Intel | `AVASvgMaker-`*`version`*`-osx-x64.tar.gz` |
| Linux, Intel and AMD | `AVASvgMaker-`*`version`*`-linux-x64.tar.gz` |
| Linux on ARM | `AVASvgMaker-`*`version`*`-linux-arm64.tar.gz` |

Unpack it, then:

- **Windows:** run `AVASvgMaker.exe`.
- **macOS:** open `AVASvgMaker.app` (drag it to Applications if you like). It opens as an app, with its
  icon in Finder and the Dock, not in a Terminal window. It is not signed with an Apple developer ID, so
  the first time macOS won't open it: choose **Done**, then in **System Settings › Privacy & Security**
  scroll down to the note about AVASvgMaker and click **Open Anyway**. If macOS says instead that the app
  "is damaged", it isn't: run `xattr -dr com.apple.quarantine AVASvgMaker.app` once in Terminal, in the
  folder it is in.
- **Linux:** run `./AVASvgMaker`. To put it in the app launcher (Omarchy's included) with its icon, run
  `./AVASvgMaker install-desktop` once; again if you move the program, and `./AVASvgMaker uninstall-desktop`
  takes it out. It writes `~/.local/share/applications/avasvgmaker.desktop` and the icon, and needs no root.

The Linux tarballs keep the executable bit; if it goes missing on the way, `chmod +x AVASvgMaker`.

**The icon** (AVASvgMaker's own): a little flowchart - a box, a decision diamond and an end circle joined
by connectors - on a page's grid. It is drawn in `AVASvgMaker/Assets/Icon/AppIcon.svg` (and
`AppIcon-small.svg`, simpler, for 16 to 24 px); `make-icons.sh` beside them renders `AppIcon.ico` (the
Windows .exe's `ApplicationIcon`, and every window's icon by `App.axaml`'s style), `AppIcon.png` (the Linux
desktop entry's) and `AppIcon.icns` (the app bundle's). `build.sh` puts the macOS program in
`AVASvgMaker.app` with the icon and `packaging/macos/Info.plist`; on a Mac it also seals the bundle with an
ad hoc `codesign`, which is how the released macOS builds are made (on a `macos-15` runner).

`AVASvgMaker --version` (or `-v`) prints the name and version and opens no window.

Or [build it yourself](#building).

## Features

**Drawing**

- **167 stencils** - basic shapes, arrows, callouts, a full flowchart set, BPMN, UML, network, electrical, logic gates and electronic, in categories that fold away, with a search box
- **Shapes of your own** - save any selection as a reusable shape and it joins the toolbox, kept between drawings and between sessions
- **Page-like canvas** - a page floating on a workspace, with a drop shadow and scrollbars; Letter, Legal, Tabloid, A3, A4, A5 or any size you type, in either orientation
- **Multiple pages** - tabs along the bottom, as a spreadsheet has them; add, rename, duplicate, delete, and drag to reorder, each on its own paper
- **Drag and drop** - drag a stencil onto the page, or click a stencil and then click where you want it
- **Grid snap** - positions and sizes snap to the grid, switchable between 5, 10, 20, 25 and 50 px
- **Rulers** - along the top and down the side, marked in page units, with the pointer's position shown on both
- **Smart guides** - dragging a shape lines it up with the edges and middles of the others, and shows what it caught on
- **Margin guide** - a dashed inset per page, to keep work clear of the edge
- **Text boxes and labels** - a text tool for standalone text, and double-click or `F2` to label any shape in place
- **Rotation** - drag the handle above a shape to turn it, or turn a selection in right angles from the menu
- **Labels that leave their shape** - a label sits top, middle or bottom, and can be dragged clear of the shape it belongs to, staying with it as it moves and resizes
- **Callouts that point at something** - drag a callout's tail wherever you like, or onto another shape's connection point, and it stays aimed there as that shape is moved about

**Connectors**

- **Connection points** - every shape offers four attachment points, sitting on the shape's own outline rather than the box around it; they light up while a connector is being drawn and the end snaps to the nearest one
- **Glue** - an end dropped on a shape, or within a grid step of one of its connection points, sticks to it and tracks the shape as it moves and resizes
- **Lines that join lines** - an end can be dropped on another connector as well as on a shape, which is where a loop back to a check belongs: it sticks a remembered fraction of the way along that line and rides along as the line re-routes
- **Right-angle routing** - routed connectors keep clear of the shapes in their way, of the two they join, and of each other; they put their bends midway across the gaps they cross, and reroute themselves whenever a shape is placed, moved, resized or turned
- **Curved corners** - a third choice beside straight and right-angle, set per connector: the same route with its turns rounded off, so the clearances, the glue and any bends you placed are unchanged; the curves reach SVG, PDF, the pictures and Visio as curves rather than as a lot of short lines
- **Sides that suit** - the points a connector was drawn with are kept until they stop facing each other, and it then takes whichever of the four sides do, weighed as a pair rather than an end at a time - so shapes that end up stacked are joined top to bottom rather than around the outside of both
- **Adjustable bends** - a selected connector offers a grab point on each end, on every bend, and on the middle of every segment; dragging a middle point adds bends, and dropping one back on the line takes it away again
- **Bends that make way** - bends placed by hand are kept while they still serve, and let go once the line has come to run through a shape or to turn a corner that is not square; the connector then routes itself again
- **Twelve line ends** - including the hollow arrow and diamond that UML needs, and the entity-relationship crow's foot family
- **Connector labels** - words on a line, in a gap cut out of it, that follow the line as it re-routes

**Editing**

- **Multi-select** - shift or ctrl click, or sweep a marquee; the selection moves, stretches, nudges, restyles and deletes as one
- **Nudging** - arrow keys, or `Alt` and the arrows from anywhere in the window, move the selection a grid step at a time
- **Grouping** - `Ctrl+G` makes several shapes one thing to click, move and resize; `Ctrl+Shift+G` breaks it up again
- **Undo and redo** - 100 steps, restoring the selection along with the page
- **Copy, paste and duplicate** - copies carry as the same JSON the file format uses, so shapes paste into another instance of the app
- **Align, distribute and match size** - line a selection up on any edge, space it evenly, or size it to the shape selected last
- **Lay out** - arranges shapes in layers by the connectors between them, down the page or across it: everything a shape points at moves one layer on, and the shapes in each layer are shuffled to pull crossing lines apart. Shapes in a container are kept side by side, so the box round them stays a box. One undo step, and the connectors route themselves over the result
- **Drawing order** - bring to front, forward, backward, send to back, for one shape or a group
- **Shape formatting** - fill and line colour, line style and weight, and for text the colour, size, font, bold, italic and alignment, applied to the whole selection from a properties panel
- **Fades** - any shape, and the paper itself, can run from one colour to another in any of five directions
- **Page furniture** - a watermark across the page and a line along the top and the bottom, which can name the page number, the count, the page's name or the date
- **Containers and swimlanes** - pools, lanes and grouping boxes that hold what is dropped into them and carry it when they move, with lanes you can drag to different heights
- **Data behind a shape** - named fields a shape carries, which its label can show and which travel with it into `.avadiag` and Visio alike

**Getting work in and out**

- **Save and load** - a native `.avadiag` document that keeps what SVG export cannot: glue, ports, hand-placed bends, containment and z-order
- **Seven export formats** - SVG, PDF and Visio as vectors, PNG, JPEG, WebP and BMP as pictures
- **Mermaid, both ways** - the page as a `flowchart` code block for pasting into a README, a wiki or a pull request, and read back the same way: paste a flowchart in and it arrives as shapes, laid out on the page, because Mermaid carries no positions of its own
- **SVG import** - reads a drawing back in as editable shapes, and says what it could not take
- **Visio import and export** - reads and writes modern `.vsdx` drawings, masters and glue included
- **Vector export** - SVG writes real SVG primitives, not a bitmap trace; PDF comes out the size the page says it is, with the text still selectable, and carries every page of a document in one file
- **Picture export** - the page rendered at 1x to 4x, on white, with no grid or selection handles in the picture
- **Six platforms** - Windows, macOS and Linux, on both x64 and ARM, each a single self-contained executable

**Fitting in**

- **Zoom and pan** - 25% to 400%, `Ctrl`+wheel about the pointer, fit-to-page, middle-drag or space-drag to pan
- **A properties panel that follows the work** - the settings on show are the ones that apply to what is selected, or to what the tool in hand is about to draw: a shape gets fill, a connector gets its route and its line ends, and both get line and text
- **Collapsible panels** - fold the shapes and properties panels out of the way to give the page the whole window
- **Thirteen themes** - Dark, Light, Solarized, Nord, Gruvbox, Dracula, Tokyo Night, Catppuccin and a high-contrast pair, chosen in **Edit -> Preferences**, previewed as you move down the list
- **Or follows the desktop** - on Omarchy the app takes the whole palette from the current theme and re-colours the moment you switch; on Windows and macOS it follows light and dark. A bare Wayland or X11 session says nothing, which is what naming a theme is for
- **Settings that outlast the session** - the theme, the formatting new shapes are given, the grid, and the paper a new drawing starts on

## Shapes of your own

![Saved shapes in the toolbox](Images/custom-shapes.png)

**Edit -> Save selection as a shape** keeps whatever is selected under a name of your choosing.
It appears in **My shapes** at the top of the toolbox and is placed like any other stencil -
dragged onto the page, or clicked and then clicked where you want it. Right-click one to rename
or delete it.

![A saved shape placed twice](Images/custom-shapes-placed.png)

A saved shape is **a piece of drawing, not an outline**. What comes back is what went in: every
shape, its colours, its font, the connectors between them, and their grouping. That is why the
thumbnail is the shapes themselves rather than a silhouette - in a list of other people's
rectangles, the colours are most of what makes yours recognisable.

It is stored as the same JSON the clipboard and the file format use, which is what makes this
almost free: placing one is a paste with an aim rather than an offset, so it already arrives as
a real copy with its own glue and its own group id - not more members of the group it was saved
from, which may well still be on the page.

The library lives beside the settings rather than beside a drawing, in
`~/.config/AVASvgMaker/stencils.json` on Linux and the equivalent elsewhere: a shape you saved
belongs to you, not to the file you happened to be working on. A library that will not parse is
ignored rather than fatal - the shapes in the drawing matter and these do not.

**A saved shape keeps exactly the grouping it was saved with.** Group the selection before
saving it if you want it to move as one thing afterwards; save it ungrouped and it arrives as
loose shapes.

## Stencils

| Category | What is in it |
|---|---|
| **Basic shapes** | Rectangle, rounded rectangle, ellipse, triangle, right triangle, diamond, parallelogram, trapezoid, pentagon, hexagon, octagon, star, cross, arrow, chevron, cloud |
| **Arrows** | Left, right, up, down, double, double vertical, bent, curved, notched, chevron |
| **Callouts** | Speech bubble, oval callout, thought bubble, rectangular callout, annotation bracket - the first four have a tail you can aim |
| **Flowchart** | Process, terminator, decision, data, preparation, database, predefined process, manual input, manual operation, document, multi-document, off-page reference, on-page connector, delay, stored data, internal storage, merge, extract, summing junction, or, display, card, collate, sort |
| **BPMN** | Start, intermediate, end, message and timer events; task, subprocess, user, service and script tasks; exclusive, parallel, inclusive and event gateways; data object, data store, group; pool, lane and container |
| **UML** | Class, interface, package, note, actor, use case, component, node, state, initial state, final state |
| **Network** | Server, workstation, laptop, router, switch, firewall, printer, mobile device, storage array, wireless access point |
| **Electrical** | Resistor, capacitor, polarised capacitor, inductor, diode, LED, zener diode, battery, DC and AC source, ground, digital ground, chassis earth, +5V, +3.3V, supply and negative rails, VCC flag, no connect, switch, fuse, lamp, transformer, transistor, amplifier, antenna, motor |
| **Logic gates** | AND, NAND, OR, NOR, XOR, XNOR, three-input AND, NAND and OR, buffer, inverter, tri-state buffer |
| **Electronic** | 555 and 556 timers, 741, LM358 and LM324 op-amps, 7400 NAND, 7402 NOR, 7404 inverter, 7408 AND, 7432 OR, 7474 flip-flop, 7486 XOR, 7447 seven-segment driver, 74138 decoder, 74245 bus transceiver, 74595 shift register, 4017 counter, ULN2003 darlington array, L293D H-bridge, MAX232, MCP23017 expander, ATmega328P, 4N35 optocoupler, a 7805 regulator, and blank DIP-6 to DIP-28 packages |

![The electrical symbols](Images/electrical.png)

A supply rail carries its voltage as the shape's own text, so `F2` turns a **+5V** into a
`+12V` or a `VBAT` - the symbol is the same bar on a stub either way, and the label is what
tells them apart.

The **Electronic** chips are drawn as dual in-line packages, and each one carries a
connection point per pin rather than the four every other shape has. The pinouts are from the
datasheets, numbered as a DIP is - down the left side from the top and back up the right, with
the notch on the top edge marking which end pin 1 is on:

![The chips](Images/chips.png)

A wire glued to pin 4 stays on pin 4 when the chip is moved, and arrives along the leg rather
than across the body. The part number in the middle is the shape's own text, so a 7400 can be
renamed to `U3` like any other label. The blank DIP-6 to DIP-28 packages are there for a chip
that is not in the list: numbered legs and no claim about what they do.

The 7805 regulator is the one part that is not a DIP. It is drawn in its TO-220 package - the
tab with the mounting hole, and three legs out of the bottom - so its pins face down, and a
wire to `IN` or `OUT` leaves it the way the part is actually wired.

![A rail into a regulator, into a chip's supply pin, and down to an earth](Images/wiring.png)

The **Logic gates** are the ANSI symbols, for a circuit drawn at the level of the logic rather
than the packages:

![The logic gates](Images/gates.png)

**A gate's inputs are places, not a side.** Each one carries a lead per input with a connection
point on the end of it, an output on the front, and an enable on top where there is one - so a
wire drawn to the upper input of an adder's XOR is still on the upper input after the gate has
been dragged, and the drawing has not quietly changed what it says. The OR family's back is a
curve, and its input leads run on to meet it rather than stopping short in the air:

![A half adder, drawn from an XOR and an AND](Images/half-adder.png)

Categories fold away, and the search box matches names *and* keywords - "wifi" finds the
wireless access point, "if" finds the decision. A few shapes appear in two categories on
purpose: a rectangle is also a flowchart Process.

Most stencils are a line of data rather than a class. Outlines are written once in a unit
square and scaled to whatever bounds the shape has:

```
new(ShapeKind.Document, StencilCategory.Flowchart, "Document",
    "M 0,0 L 1,0 L 1,0.84 C 0.75,1.06 0.25,0.62 0,0.84 Z")
```

An optional second path is stroked over the outline without being filled - the compartment
lines of a UML class, the bricks of a firewall, the marker in a BPMN gateway. Whole families
share one outline and differ only in that marker, which is exactly how the notation is
defined: the four gateways *are* one diamond with four different marks in it. The same definition produces both the
on-screen geometry and the exported SVG, so the two cannot drift apart.

## Pages

![Page tabs](Images/page-tabs.png)

A document holds as many pages as you like. They appear as tabs along the bottom of the
drawing area once there is more than one - a single page needs no tab bar, so it does not get
one. Click a tab to turn to that page, drag it to move it among the others, double-click it to
rename it, or right-click for the rest: duplicate, delete, move left, move right. The **Page**
menu carries the same commands, with `Ctrl+PageUp` and `Ctrl+PageDown` to turn pages and
`Ctrl+Shift+P` to add one.

A tab being dragged moves through its neighbours as you go, so the order you are about to get
is the order you can see. However many tabs it crosses, the page moves once: the drag is a
single step on the undo history, not one per neighbour passed.

Pages are independent. A connector glues to shapes on its own page and a container holds
shapes on its own page, so nothing on one page can point at anything on another - which is
what makes a page safe to delete, duplicate or reorder without looking at the rest of the
document. Duplicating a page copies its contents through the file format, so the copies are
real copies with their own glue rather than references shared with the page they came from.
Deleting a page with anything on it asks first, since there is no other way back to it.

**Each page carries its own paper**, so one document can hold a portrait page, a landscape
one and an A5 note. A new page takes its size from the page you made it on, which is nearly
always what is wanted, and page setup offers to apply a size to every page at once when there
is more than one. The selection does not follow you across pages, and a label part-way through
being typed is finished on the page it was started on.

**Which page is in front of you is not an edit.** Like the selection, it is carried alongside
the undo history rather than recorded in it, so turning pages never fills the history with
steps - but undo still lands you back on the page an edit was made on, with the selection as
it stood. Adding, deleting, renaming and reordering pages *are* edits, and undo as usual.

## Page setup and image export

![Page setup](Images/page-setup.png)

**File -> Page set up** sets the paper the current page sits on - or, with **Apply to every
page**, all of them at once. Pick one of the six presets -
Letter, Legal, Tabloid, A3, A4 or A5 - or type a width and height; picking a preset or
flipping the orientation fills the boxes in, and typing your own numbers moves the size
box to *Custom*. A **Fit to the drawing** button sizes the page to what is on it, with a
small margin. Sizes are given in pixels at 96 DPI, with the inch and millimetre equivalents
alongside. **Margin** draws a dashed inset on the page to line work up against; it is a guide
and nothing more - nothing is stopped from being put outside it, and nothing is clipped by it.
Set it to 0 for none. The page size and margin are part of the document, saved with it and
undoable like any other edit. Shrinking the page leaves the shapes where they are, as Visio does, so anything now
past the edge stays put until you move it - at which point it is clamped back onto the page.

![The export menu](Images/export-menu.png)

**File -> Export** holds all seven formats, vectors first: **SVG** (`Ctrl+E`), **PDF** and
**Visio**, then **PNG** (`Ctrl+Shift+E`), **JPEG**, **WebP** and **BMP**. Visio has a section
to itself [further down](#visio-drawings), since reading one is the harder half.

Whichever you pick, what is exported is the page and only the page: white paper, no grid, no
selection handles, no workspace around it, whatever the screen happens to be showing.
Containers are laid out and connectors routed before the render, so an export straight after
opening a file matches what the app would draw.

**PDF** is a vector export, so there is no size to settle first. A page comes out its true
physical size, so a Letter page prints on Letter paper, and the text stays selectable and
searchable rather than being flattened into outlines. This is the one to send to a printer or
attach to a ticket.

PDF is also the only export that can hold a whole document, so it is the only one that asks:
a document of several pages offers **All pages** or **This page only**. Every other export
writes a single picture, and writes the page in front of you.

Each page goes into the PDF at its own size, so a landscape page among portrait ones comes out
landscape rather than being squeezed onto the others' paper.

The four **picture** formats share one dialog: 1x, 2x, 3x or 4x, with the pixel size each
scale produces shown against it, and anything over 100 megapixels refused. JPEG and WebP add
a quality setting, because they are the two that throw detail away.

![Exporting a picture](Images/export-image.png)

| | |
|---|---|
| **PNG** | The default, and the right answer nearly always. Lossless, transparent where the page is not, and small for flat diagram colours |
| **JPEG** | For where nothing else is accepted. A diagram is the worst case for it - flat colour and hard edges are exactly what its ringing shows up on - so the quality default is high and the dialog says so |
| **WebP** | Smaller than PNG at moderate quality, larger than PNG at maximum. Worth it only if the thing receiving it asks for WebP |
| **BMP** | For the tools that will take nothing else: some older Windows software, a few embedded and print workflows. 24-bit uncompressed, the variant everything that reads BMP can open. Its exact file size is worked out and shown before you commit to it, because it is a large one |

### Reading Mermaid in

Mermaid goes the other way too. **File -> Import -> Mermaid** reads a flowchart written as text
onto a page of its own, which is the thing a picture in a README is worst at: you can paste the
diagram out of a pull request, move it about, and send it back as a picture or as Mermaid again.

```mermaid
flowchart TD
    a([Idea]) --> b{Worth doing?}
    b -->|no| z[/Drop it/]
    b -- yes --> c[Write it]
    subgraph review["Review"]
        d[Read it]
        e{Happy?}
    end
    c --> d
    d --> e
    e -->|no| c
    e -->|yes| f[(Merge)]
    f ==> g([Shipped])
```

![A Mermaid flowchart read in as a drawing](Images/mermaid-import.png)

Mermaid carries no positions at all, so the shapes are laid out on arrival by the same pass
**Arrange -> Lay out** uses - which is why this could not be written until there was one. The
brackets round a label choose the shape, the arrow says how the line is drawn, words on a line
come across either way of writing them, a subgraph becomes a container - its members kept together while the page is laid
out - and `style` lines set the paint. Fences and `%%` comments are ignored, so a block copied
whole out of a README works.

## Importing SVG

![An SVG and the same file imported](Images/svg-import.png)

**File -> Import -> SVG...** reads a drawing onto a page of its own - a new page rather than the one
you are on, so what arrived can be looked at without landing on top of work already done.

Writing SVG is a translation; reading it is an interpretation, and a lossy one. SVG can say far
more than this editor can hold, so the importer reads the part of the language that maps onto
shapes with a fill, an outline and a label, **and says plainly what it could not take** -
"Imported 8 shapes - left out 1 image". What comes out is a drawing you can edit, not a
facsimile of the file.

| Read | |
|---|---|
| **Elements** | `svg`, `g`, `rect`, `circle`, `ellipse`, `line`, `polyline`, `polygon`, `path`, `text` |
| **Paths** | Every command, relative and absolute, including the `S` and `T` shorthands. Arcs become beziers, since the stencil language has none |
| **Transforms** | `translate`, `scale`, `rotate`, `matrix`, `skewX`, `skewY`, nested and composed |
| **Styling** | Fill, stroke, width, dash pattern, font family, size, weight, slant and anchor - as attributes or in a `style`, and inherited down the tree |
| **The page** | `width`, `height` and `viewBox`, which becomes the transform onto the page |

| Not read | |
|---|---|
| **The page background** | A drawing that opens with a rectangle the size of itself is painting its background, which here is the page. Every SVG this editor writes begins with one |
| **Gradients, patterns, filters, masks, clip paths** | Nothing in this editor can hold them |
| **`image`, `use`, `symbol`, stylesheets** | Counted and reported rather than silently dropped |
| **Units other than the absolute ones** | `px`, `pt`, `pc`, `mm`, `cm` and `in` convert; percentages need a context the importer does not carry |

Anything the model has a shape for becomes that shape - a `rect` is a rectangle you can resize,
a `circle` an ellipse. Anything else becomes a **path shape**, which carries its own outline in
the same unit-square language a stencil uses, and so needs no drawing or exporting of its own:
it scales when resized exactly as a stencil does. A turn in a transform becomes the shape's own
angle, which it now has; stroke widths and font sizes are scaled by the transform, so a drawing
whose `viewBox` does the scaling comes in at the weights it was drawn at.

Text is the weakest part, and knowingly so. SVG places text by a baseline and gives no extent,
so the importer invents a box that comfortably holds the words and can be resized afterwards.
The words, the size, the colour, the weight and the alignment all survive; the exact placement
is an estimate.

## Visio drawings

![The same drawing, before and after a trip out to .vsdx and back](Images/visio-roundtrip.png)

**File -> Import -> Visio drawing...** reads a modern `.vsdx`, one page of the drawing to one
page here. **File -> Export -> Visio...** writes one, every page of the document in the one
file.

### What a .vsdx is, and why reading one is work

A `.vsdx` is a zip of XML parts. A shape in it is not an element with attributes but a list of
named cells - `PinX`, `Width`, `LineColor` - and almost none of a real drawing's shapes carry
their own. A rounded rectangle on a Visio page usually says only *I am a stamp of master 9,
here, this big*, and everything that makes it a rounded rectangle lives in the master.

The inheritance goes further than that, and this is the part that decides whether an importer
works on real files or only on made-up ones:

- A shape with no geometry of its own draws its **master's**.
- A shape **inside** a stamped group answers to one particular shape **within that master**, by
  that shape's own ID - not to a master of that number, which is a different thing entirely and
  the wrong shape when there happens to be one.
- A shape that redraws **part** of what it inherits keeps the rest: sections merge by index,
  rows merge by index within a section, and cells merge within a row. A file that says only
  *the third corner moved to here* means every other corner still comes from the master - and
  the opening `MoveTo` usually is not restated at all, so a section read on its own has no
  beginning.
- A master states its geometry in the master's own inches and leaves the instance to rescale it
  by formula. The formulas are not evaluated here; instead each number is measured against the
  sheet that wrote it, which comes to the same thing for any shape scaled evenly.

Get any of that wrong and the file still opens - it just draws the wrong picture, quietly. This
importer was written against genuine Visio-produced files, and the geometry it read from them -
stick figures, use-case ellipses, a Classic border-and-title-block - came out matching what
those files draw.

### What is read

| | |
|---|---|
| **Pages** | Each page at its own size, in inches converted at 96 to the inch, with Visio's y-up origin turned over to ours. Background pages are scenery for another page and are counted rather than imported |
| **Geometry** | `MoveTo`, `LineTo`, `ArcTo`, `EllipticalArcTo`, `Ellipse`, `CubBezTo`, `QuadBezTo` and their relative forms. Arcs become beziers, solved through the three points the file gives; an elliptical arc is solved by squashing its ellipse into a circle and carrying the answer back. `NURBSTo` and `PolylineTo` are taken as straight runs to where they end |
| **Masters** | Resolved for the shape, for the shapes inside it, and cell by cell, as above |
| **Styles** | A shape takes what it does not state from a style sheet, and a style sheet from another in turn, so a drawing's ordinary formatting sits several links out from the shape that shows it. Which chain a cell follows is decided by what the cell is - a line matter, a fill one or a text one - since a shape points at three styles at once |
| **Frames** | A group's own turn, flip and stretch reach everything it holds, rather than only shifting it sideways. Where the model has no room for a mirror the flip is folded into the outline, since every mirrored frame is some turn of a shape flipped once |
| **Theme colours** | A colour cell may name a colour, number one in the drawing's table, say "Themed", or say nothing at all - which for a quick-styled shape also means the theme. The theme's variations are read from the theme part, and the shape's quick-style cells count along them |
| **Splines** | A `PolylineTo` draws every corner its formula lists. A `NURBSTo` is evaluated as the curve it describes, weights included, and sampled into a smooth run |
| **Fades** | A fill that runs between colours, which Visio marks with a fill pattern of its own and keeps as a section of stops. There is room for two here, so the ends are taken and any stop in between is lost |
| **The paper** | A page sheet in Visio has no fill at all, so a coloured page there is a shape covering one. A page that opens with an unstroked shape the size of itself is read as the paper rather than as something to click on - and written back out the same way |
| **Style** | Line colour, weight and pattern; fill colour. A section Visio will not fill is kept off the body, so a line ruled across a shape's face stays a line instead of being swallowed by the fill |
| **Text** | The words, and the size, weight, slant, colour and alignment from the shape's `Character` and `Paragraph` sections. Also the block they sit in, which Visio sizes and pins separately and which need not be on the shape at all - the name under a stick figure hangs below it |
| **Data** | A shape's `Property` section, name by name, with the master's definitions and the shape's own answers merged. Data on a group goes to whatever is drawn in its place, a group being only the shapes inside it. Rows Visio marks invisible are the drawing's own book-keeping and are left where they are |
| **Connectors** | A shape with a begin and an end becomes a connector. The page's `Connects` list says which end is stuck to which shape, and whether it is stuck to the shape itself - free to leave from wherever suits - or held to one named connection point. Whether each end is drawn with something is read; which of Visio's forty-odd line ends it is, is not |
| **Groups** | Read through, each child placed in its parent's frame |

| Not read | |
|---|---|
| **Themed fills** | A themed *line* is resolved; a themed *fill* is not. Visio tints one through a quick-style matrix that is not read here, and a shape painted solid in its own line colour would be further from the truth than an empty one. A fill the drawing states outright is used |
| **Formulas** | Cells carry both a computed value and the formula behind it. Only the value is read - except on the rows that draw a spline, where the run of control points is in the formula and nowhere else |
| **Spline knots** | A `SplineStart` and its `SplineKnot` rows state one control point each, and how their knots run cannot be settled from the file alone, so the run of points itself is drawn. A `NURBSTo` states its own degree and knots, and its knot vector is taken to be clamped - the ordinary reading, which pins the curve's ends to the first and last control points |
| **Which line end** | Visio numbers its line ends out of a gallery of some forty-odd. The twelve here are a different set, chosen for UML and entity-relationship notation, and nothing in the file says which of its numbers is which shape. So an end that is drawn becomes a plain arrow, and one that is not stays empty - which is the part that can be read for certain, and the part that carries the direction of the line |
| **Gradients, shadows, images, OLE objects** | Nothing here can hold them |
| **Layers, data, hyperlinks** | Not part of this model |

As with SVG, the importer **says what it left out** - "Imported 39 shapes - left out 2 shapes
with no outline" - rather than dropping it silently.

### What is written

Everything Visio would inherit from a master is stated outright instead, so the file stands on
its own and needs no stencil to open. Positions and curves are written as fractions of the
shape, which is how Visio's own files put them, so a shape resized in Visio keeps its
proportions.

Shapes, their outlines, fills, line colours, weights and dash patterns, rotation, text and how
it is set, fades, connectors, and glue - both kinds - all go. A line end that is drawn at all goes out
as a plain arrow, for want of a mapping between the two galleries; that loses a hollow arrow's
meaning, where it used to lose the end altogether. The package holds
the parts a Visio file is made of: content types, package and document relationships, a
document part, a pages part, and a part per page.

**One honest limit.** There is no copy of Visio here to open what this writes. The exporter is
built to the file format and its output is read back by the importer - the round trip above is
the test, and it is in the suite as thirty-odd assertions on shapes, colour, text, rotation,
glue and page count - but *it has not been opened in Visio itself.* If you try it, the result
either way is worth knowing.

## Mermaid

![The page as Mermaid](Images/mermaid.png)

**File -> Export -> Mermaid...** writes the page as a Mermaid `flowchart` and shows it, coloured,
to be read and copied.

The colouring is [SyntaxColorizer](https://github.com/Harlock123/SyntaxColorizer), which learned
Mermaid for this - one of the few highlighters that knows the language rather than approximating
it with something adjacent.

It is shown rather than saved because that is what it is for. Every other export here writes a
file; this one is text to paste into a README, a wiki or a pull request, where it stays readable
in a code review and can be edited as text by someone who has never seen this editor.

It is also the one export that **gives up the drawing rather than reproducing it**. Mermaid does
not take positions at all - there is no syntax for them. You say what connects to what and a
layout engine works out the arrangement, placing each node by how deep it sits in the chain. So
what goes out is the drawing's meaning: its boxes, the shape of each, what they say, what joins
them, and which boxes are inside which container.

![A drawing, and the Mermaid exported from it](Images/mermaid-before-after.png)

Both halves of that are the same diagram. Every shape kept its kind, its colour and its words;
the dashed line stayed dashed, the labels stayed on their lines, and the container came through
as a subgraph. What did not survive is where anything was: the three boxes drawn in a row across
the top come out stacked, because the connectors run through them in a chain and a chain is what
Mermaid draws.

That is worth knowing before you reach for it. A diagram that is a flow of steps travels well.
A diagram whose point is its arrangement - a floor plan, a rack layout, a network laid out to
match the building - does not, and you want SVG or PDF for that.

| | |
|---|---|
| **Shapes** | Each becomes the node nearest it in Mermaid's vocabulary - a diamond to `{}`, an ellipse to `(())`, a cylinder to `[()]`, a hexagon to `{{}}`, and anything Mermaid has no shape for to a plain box |
| **Direction** | Mermaid takes one, and the drawing already knows which way it reads: whichever way its connectors mostly run. A page with no connectors goes down |
| **Lines** | Solid, dashed and thick each have their own arrow, with or without a head, and a connector's label goes on the line |
| **Containers** | A pool, lane or box becomes a `subgraph` holding what is inside it |
| **Paint** | A shape painted away from the default carries a `style` line |
| **Labels** | Always quoted, so a label full of brackets stays a label. A quotation mark and a bar are written as entities: quoting settles what a bracket means, but a bar is what ends a line's label |

What cannot go, and is said rather than dropped: a shape's angle, a fade, a text box, a page's
own furniture, and any connector not joined to a shape at both ends - Mermaid joins one named
node to another, and a line with a loose end names neither.

That last one is a useful check on a drawing. A connector that *looks* attached but reports
itself as joined to nothing was never glued, and would have come adrift the moment the shape
was moved.

Every case above was put through Mermaid's own parser while this was written, including a page
of all ninety-odd shape kinds at once and labels full of brackets, quotes, bars and arrows.

## Rulers and guides

![Smart guides while dragging](Images/smart-guides.png)

Three things help work line up, and all three are only guides - none of them constrains where
a shape may go:

- **Rulers** run along the top and down the side, marked in page units, with a marker on each
  following the pointer. `View -> Rulers` folds them away.
- **Smart guides** line a dragged shape up with the edges and middles of the others when it
  comes within a few pixels, and draw the line it caught on so it is clear what happened. They
  beat the grid, and the grid still catches whichever axis nothing lined up on. `View -> Smart
  guides` turns them off, leaving the grid alone in charge.
- **The margin** is a dashed inset drawn on the page, set per page in Page setup and off by
  default. Nothing is stopped from being put outside it and nothing is clipped by it; it is
  there to be lined up against, which is why it is drawn under the drawing rather than over it.

## Files

| | |
|---|---|
| **`.avadiag`** | The native format - JSON, human-readable and diffable. Round-trips everything: pages with their names and paper sizes, shapes, labels, colours, z-order, and the glue, ports and routing of connectors. This is the one to save your work in |
| **`.svg`** | Export, and import. Standards-compliant SVG for handing to another tool. Lossy as a working format either way: glue, grouping and tool state are not representable, so a drawing that goes out and comes back is shapes rather than the document it was |
| **`.png`** | Export only. The page rendered at 1x, 2x, 3x or 4x, for pasting into a document or a chat where SVG is not welcome |
| **`.jpg`** | Export only. Lossy, no transparency, quality adjustable. There when something insists on JPEG |
| **`.webp`** | Export only. Lossy, quality adjustable. Smaller than PNG at moderate quality |
| **`.bmp`** | Export only. The same render as the PNG, written as a 24-bit uncompressed Windows bitmap, for tools that will take nothing else. Much the larger file for exactly the same picture |
| **`.pdf`** | Export only. Vector pages at their true physical size, each at its own, with the text left as text - the whole document in one file, or just the page you are on. The one to print or to attach |
| **`.vsdx`** | Export, and import. Modern Visio, every page of the document in the one file. Lossy in both directions, and honestly so - see [Visio drawings](#visio-drawings) |
| **Mermaid** | Export only, and shown rather than written. The page's meaning as a `flowchart` block - see [Mermaid](#mermaid) |

A file records its format id and a version number, and the reader refuses both foreign JSON
and files written by a future version rather than loading them incorrectly. Version 2 added
connection ports and routing, version 3 hand-placed bends, and version 4 the line style;
older files still load, and version 1 connectors keep their original straight routing. Version 5
added containers, version 6 multiple pages, version 7 a paper size per page, version 8 lane
heights, version 9 the font a label is in, version 10 grouping, version 11 the margin guide,
version 12 rotation, version 13 shapes carrying an outline of their own, version 14 a
connector label moved by hand, version 15 markings drawn over a path's face and not filled, and
version 16 where a label sits in its shape - or outside it, and version 17 the data a shape
carries, version 18 fades and a page's own furniture, and version 19 where a callout's tail
points. Older files still load: a version 5 file, which
had no page record around its shapes, becomes a document of one page; a file up to version 6,
which kept one size for the whole document, puts that size on every page it has; a file up to
version 7 has no lane shares, so its pools come back evenly divided, which is how they were
drawn; a file up to version 8 has no font settings, so its labels come back plain and centred,
which is how they were drawn; a file up to version 9 has no groups, because there were none to have; and
a file up to version 10 has no margins, so its pages come back without one; and a file up to
version 11 has no angles, so its shapes come back upright; and a file up to version 12 has no
outlines of its own, because nothing could make one; and a file up to version 13 has no moved
labels, so they sit where the line puts them; and a file up to version 14 has no markings over
a path, because nothing could make those either; and a file up to version 15 puts every label
in the middle of the shape it belongs to, which was the only place there was; and a file up to
version 16 has no data on its shapes, there having been nowhere to put any; and a file up to
version 17 has white paper, flat fills and bare pages, none of which could be said otherwise; and a file
up to version 18 has its callouts pointing where every callout used to point, there having been
no way to aim one. The on-disk
records live in `Engine/DiagramFile.cs`, separate from the shape classes, so shapes can be
renamed or reorganised without invalidating files already saved.

```json
{
  "format": "avasvgmaker.diagram",
  "version": 1,
  "pageWidth": 816,
  "pageHeight": 1056,
  "shapes": [
    { "id": 1, "kind": "Rectangle", "x": 90, "y": 110, "width": 120, "height": 80,
      "text": "Load order", "fill": "#ffdce9fb", "stroke": "#ff2d6cdf" },
    { "id": 4, "kind": "Connector", "stroke": "#ff2d6cdf", "strokeThickness": 4,
      "connector": { "startX": 150, "startY": 150, "endX": 450, "endY": 500,
                     "startShapeId": 1, "endShapeId": 2,
                     "startCap": "Dot", "endCap": "Diamond" } }
  ]
}
```

List order is z-order, `id` is what connectors glue to, and a connector omits the box
fields because its end points define it.

## Toolbar

| Group | What it does |
|---|---|
| **File menu** | New, Open, Save, Save As, Page set up, Page furniture, Import (SVG, Visio), Export (SVG, PDF, Visio, Mermaid, PNG, JPEG, WebP, BMP), Exit |
| **Edit menu** | Undo, Redo, Cut, Copy, Paste, Duplicate, Select all, Delete, Clear page, Reset connector route, Reset label position, Shape data, and saving a selection as a shape of your own |
| **Arrange menu** | Align (6 ways), Distribute (2), Make same size (3), the four drawing-order commands, rotating left, right or straight, grouping and ungrouping, and evening a pool's lane heights |
| **Page menu** | New, Duplicate, Rename, Delete, Previous, Next, and moving the page left or right among its siblings |
| **View menu** | Zoom in, Zoom out, Actual size, Fit page, rulers, smart guides, and folding either side panel away - plus a zoom box in the status bar |
| **Select / Text box / Connector** | What a click on the page does. Text and Connector drop back to Select after one use of the text tool; the connector tool stays armed so several can be drawn in a row |
| **Start / End** | The cap on each end - see below |
| **Route** | Straight, or right-angle routing that avoids the shapes in the way |
| **Weight** | Connector line width, 1-4 px |
| **Snap / Show grid / size** | Grid behaviour and spacing |
| **Delete / Clear page** | Page actions |

The Start, End and Weight pickers apply to the selected connector and become the defaults
for the next one drawn. Selecting an existing connector pulls its settings back into the
toolbar. Weight is the same setting as the properties panel's, written in one place, so
changing either updates the other.

## Properties panel

Down the right-hand side, applying to everything selected:

| | |
|---|---|
| **Fill** | Colour from a 24-swatch palette or a hex value, or None for a shape with no fill at all; and a **fade** to a second colour in any of five directions |
| **Line** | Colour or None, style (solid, dashed, dotted), and weight |
| **Text** | Colour, size, font, bold, italic, and where the label sits in its shape - left, centred or right, and top, middle or bottom |

![Label formatting](Images/text.png)

The font list is what is actually installed on the machine, with the application's own font
at the top; offering fonts that are not there would only produce labels that draw in something
else. An exported SVG names the font with a generic behind it, so a drawing handed to someone
without that font still reads.

Where the selected shapes disagree, a control shows a dash - or, for bold and italic, sits
between on and off - rather than the first shape's value; choosing something then applies it
to all of them. With nothing selected the panel
sets the formatting for the next shape drawn, so a colour can
be chosen once and then used for several shapes. Formatting a selection also updates that
default. A new text box keeps its transparent fill rather than taking the current one, but it
can still be given a fill afterwards.

![Labels down the shape, and one that has left it](Images/labels.png)

A label sits in the middle of its shape unless told otherwise, and the second row of alignment
buttons moves it to the top or the bottom.

![The grip that moves a label, and the block the words are wrapped into](Images/label-grip.png)

A label can also leave its shape altogether - which is how a name hangs under a stick figure.
Select a shape with a label and a **grip** appears out to its side, on a stalk like the turn
handle's: drag it and the label goes with it, and a dashed box shows where the words are being
wrapped. Once the label has a block of its own, that block has **corners**, and dragging one
makes it wider or taller - so a label taken off a narrow shape need not go on wrapping to that
shape's width. **Edit -> Reset label position** puts the whole thing back.

The grip is off to the side rather than on the words, because the middle of a shape is how you
take hold of the shape itself. While the block is still the shape, its corners step a handle's
width outside the shape's own, so that both can be grabbed; once the label has a block
somewhere of its own they sit on it. Both grip and corners are violet circles, against the
shape's square handles in the desktop's accent colour and the turn handle's fixed yellow -
three kinds of handle that mean three different things, and none of which should be mistaken
for another.

Where the label sits and how big its block is are both held as fractions of the shape rather
than as a position on the page, so they travel with the shape when it moves, scale with it when
it is resized, and swing round with it when it is turned. Both are saved with the drawing, and
both survive a trip out to Visio and back.

## Data behind a shape

![Two boxes with the same label, and the data behind one of them](Images/shape-data.png)

A shape can carry **data**: named fields, each with a value. `Edit -> Shape data...`, or `F4`,
opens what one shape carries and lets you add to it, change it, or take it away.

This is the thing a diagram tool has and a drawing tool does not - a box that *is* a server,
rather than a box that says "server".

The fields are put on the page by naming one in the shape's label, in braces. A label of

```
{Host}
{Role}, owned by {Owner}
```

draws as **db01 / primary, owned by Accounts**, and goes on drawing the right thing when the
answer changes: the label is not a copy of the value, it is a question the shape answers each
time it is asked. Both boxes above carry that identical label.

Only a name that matches a field is replaced, so there is nothing to escape and a label that
happens to contain braces is not mangled for it - `{note}`, with no field of that name, is
drawn exactly as typed. A name is matched whatever case it is written in.

A field has a **name**, which is what the label calls it, and may also have a **label** of its
own for when the name is not what you would want to read on screen - `Owner` named in the text,
"Owned by" shown in the dialog.

The data is the shape's own. It is saved with the drawing, copied with the shape, and carried
out to Visio and back: Visio keeps the same thing in a shape's Property section, and a drawing
whose stencil defines fields - a name, a location, a room - arrives with those fields on the
shapes that have them, ready to fill in.

## Fades

![Fades on shapes and on the paper](Images/fades.png)

Any shape can be filled with a **fade** that runs from one colour to another: tick **Fade to**
in the properties panel, pick the far colour, and choose which way it runs - down, up, across,
back or diagonally. The fill colour stays the near end, so a shape that stops fading keeps the
colour it had.

It works on everything a colour works on, pools and lanes and containers included, which is
where a fade earns its keep: a band of colour at the heading of a lane that thins out across
the rest of it reads as a heading without shouting.

The **paper** fades the same way, from **Page setup**. A page that is not flat white is often
all a diagram needs to stop looking like a screenshot of a spreadsheet.

Two stops and an angle, and no more than that. Three stops, a radial sweep, a mid-point that is
not the middle - those are a painting tool's business, and each would have to be carried
through the file, the SVG, the PDF and Visio for the sake of an effect nobody asked for.

A shape's fade goes out to Visio and comes back: Visio marks one with a fill pattern of its own
and keeps the run of colours in a section beside it. Visio allows as many stops as it likes, so
a drawing that comes in with more than two keeps its ends and loses the middle.

The paper travels too, though not as a page setting - a Visio page sheet has no fill at all,
and a coloured page there is a shape covering one. So it goes out as that shape and is read
back into the paper again, which is also how a Visio drawing that paints its own background
arrives here as a coloured page rather than as a sheet over the top of everything.

## Page furniture

![A page with a watermark, a header and a footer](Images/page-furniture.png)

**File -> Page furniture...** puts a **watermark** across the page and a line of text along the
**top** and the **bottom**.

None of it is a shape. It cannot be selected, dragged or glued to, and it is drawn by the page
rather than being part of the drawing - which is the point of it: a footer that could be
dragged out of place would be worse than no footer. The watermark goes under the drawing so
that what is on the page stays readable over it; the header and footer go over.

A header or footer can name things in the same braces a shape's label uses, so there is one
thing to learn rather than two:

| | |
|---|---|
| `{page}` | Which page this is |
| `{pages}` | How many there are |
| `{name}` | The page's name, as the tab shows it |
| `{date}` `{time}` | When it was drawn - filled in as it is drawn, not as it was typed |

So a footer of `Page {page} of {pages}   ·   {date}` is right on every page and stays right
when pages are added, removed or reordered. It is saved as the question, not the answer.

The watermark is sized to cross the page rather than set in points: what it is for is to be
unmissable. It can run diagonally, across, steeply or straight up.

Either can be set on this page alone or on every page at once.

## Rotation

![Turned shapes](Images/rotation.png)

A selected shape carries a round handle on a stalk above it: drag that to turn the shape about
its middle, holding `Shift` to snap to 15°. **Arrange -> Rotate left**, **Rotate right** and
**Straighten** do it in right angles, to a whole selection at once. Each shape turns about its
own middle rather than about the middle of the selection - turning a selection as one block
would move the shapes as well as turn them, which is a different thing to want and not what a
turn handle offers.

**Rotation is a way of drawing a shape rather than a change to it.** `Bounds` stays the upright
rectangle it always was, so moving, resizing, snapping, aligning, distributing and clamping all
go on working in exactly the terms they did. Only three things have to know about the angle:
drawing, hit testing, and where the connection points are - which is why this could be added
without disturbing the rest.

That decision shows through in ways worth knowing. A turned shape is hit-tested by turning the
*pointer* back rather than by turning the shape, so the geometry is only ever built upright. Its
resize handles ride round with it, and resizing works in the shape's own frame, so the corner
you grab is the corner that moves. A connector glued to a turned shape leaves from the turned
connection point, in the turned direction, so it still meets the shape square on. The selection
box and the marquee, though, stay upright - they are drawn round the bounds, not round the
turned outline.

A connector has no angle of its own, being a path between two points; a lane is placed by its
pool. Neither offers a turn handle, and the menu commands skip them.

## Grouping

`Ctrl+G` makes one thing of two or more shapes: clicking any member picks the whole group,
and it then moves, stretches, restyles and deletes as one. `Ctrl+Shift+G` breaks it up again -
from any member, since picking one picks them all. Sweeping a marquee across part of a group
takes the whole of it.

A group is **an id shared by its members**, not an object that holds them. That is what lets a
shape be grouped and still sit in a pool - the two are different fields and neither has to know
about the other - and it means grouping costs a drawing nothing but a number on each shape.
Nothing has to be kept in step: there is no group object whose bounds, drawing order or
lifetime could drift away from what it is supposed to contain.

The price is that **groups do not nest**. Grouping a group with something else makes a single
larger group rather than a group of groups, because one number per shape cannot say more than
that. In exchange, ungrouping is exactly as predictable: it frees everything the group had.

A pasted copy of a group is a group of its own rather than more members of the one it was
copied from, which may well still be on the page.

## Containers

![Swimlanes](Images/swimlanes.png)

A pool, lane or grouping box holds what is put into it:

- **Dropping a shape inside adopts it**, and dragging it out lets it go. The *innermost*
  container wins, so a shape dropped on a lane joins the lane rather than the pool around it.
- **Moving a container carries its contents**, without moving anything twice when both the
  container and something inside it are selected. That holds however it is moved - dragged, or
  nudged from the keyboard, both of which ask the same question of the document.
- **Lanes belong to their pool** and are positioned by it, so they follow when the pool is
  moved or resized. A lane has no resize handles of its own, and cannot be dragged around
  freely - the pool decides where it sits. **Dragging a lane reorders it** among its siblings
  instead, which is the only move a lane meaningfully has.
- **Lanes can be different heights.** Drag the line between two lanes to move it: one gains
  what the other gives up, and the lanes above and below stay where they are. A lane will not
  be dragged below 24 px, so none can be squeezed out of existence, and the line only answers
  where there is nothing else to click - a shape lying across it keeps the click. **Arrange ->
  Even lane heights** puts a pool's lanes back on equal shares.
- **A lane's height is a share, not a size.** Lanes divide the pool's body in proportion to
  their shares, and every lane starts with one. So an untouched pool is divided equally, a
  lane given twice its neighbour's share is drawn twice as tall, and resizing the pool keeps
  whatever proportions the lanes were given rather than flattening them back out.
- **A lane's contents travel with it.** Whenever a lane's band changes - because it was
  reordered, or because the pool was resized - what it holds moves by the same amount.
  Otherwise the shapes stay put while the band slides out from under them.
- **Deleting a container asks** whether to take the contents with it. Keeping them drops them
  onto the page rather than leaving them pointing at something that no longer exists.

Only a container's title band and its border are clickable. The interior is left alone so it
can be swept with the marquee and dropped into - clicking the middle of a pool to pick up the
pool would make it nearly impossible to use. Containers are also hollow, so their contents
read against the page rather than against a second wash of colour.

A shape covering most of the page is treated as a backdrop, and clicking it selects it without
bringing it to the front. Raising one would put an opaque sheet over the whole drawing and bury
everything behind it, which looks exactly like the work having been deleted. The same reasoning
applies to a container, below, and for the same reason.

A container is always drawn before the shapes it holds, and that rule is restored after any
reordering rather than being left to each operation to respect - otherwise bringing a lane to
the front puts it in front of its own contents, and a lane with an opaque fill then hides them
completely. For the same reason, clicking a container does not raise it: a backdrop that
jumped forward because it was clicked would bury whatever the click was aimed past.

Containment is held on the child as a single reference rather than as a list on the parent, so
a shape has exactly one container and the document stays one flat list in z-order. It is
resolved on load in the same second pass as connector glue, and for the same reason: a shape
can name a container that has not been built yet.

## Line ends

Notation lives in the ends of a line, not in the boxes, so the connector ends cover what UML
and entity-relationship diagrams need:

| End | What it means |
|---|---|
| None, Arrow, Open arrow, Dot | The general-purpose ones |
| Diamond | UML composition |
| Hollow diamond | UML aggregation |
| Hollow arrow | UML generalisation - a closed, unfilled triangle |
| One, Many, Zero or one, One or many, Zero or many | The entity-relationship crow's foot family |

![Connection points on the outline](Images/connection-points.png)

**Connection points sit on the shape, not on the box around it.** A line meets a triangle on
its sloping side, a hexagon on its corner and a cylinder on the curve of its cap, rather than
stopping short in the empty corner of a bounding box. For a rectangle nothing moves, and nor
does it for an ellipse or a diamond, whose outlines already touch the box at the middle of
each side - so drawings made before this look exactly as they did.

A handful of stencils are hollow where their middle would be - a bowtie, a stick figure, a
curved arrow - and there is no outline to walk out to along the way. Those keep the four
points of the box, which is what every shape had before.

![A loop coming back onto the line that feeds a check](Images/line-to-line.png)

**A line can end on another line.** An end dropped on a connector sticks a remembered fraction
of the way along it and rides along as that line re-routes, which is where a loop back to a
check belongs - on the run that feeds the check, rather than alongside every other line that
ends at the check itself.

![Two connectors taking different ways round](Images/routing.png)

**Routed connectors keep out of each other's way as well as out of the shapes'.** Where two
lines would take the same detour round the same obstacle and be drawn one on top of the other,
the second takes another way round. It is a preference and not a rule: a corridor with room for
only one line is still better used than not reached at all, so lines share one where they must.
Crossings are left alone - two lines meeting at right angles are only a crossing, and often
unavoidable.

Each connector keeps clear of the ones routed before it and only of those. Letting them all
avoid each other would let two chase one another round the page for ever, each moving aside
from where the other has just been; an order that only looks backwards cannot come round on
itself. Drawing order is the order used, so the same page always routes the same way, and a
file reopened routes exactly as it did when it was saved.

![A connector selected, and the settings for it](Images/connector-properties.png)

**A connector is formatted from one place.** Its route, its line ends, its colour, weight and
style, and the font of its label are all in the properties panel, and the panel shows the
sections that apply to what is in hand: a connector has no fill, so there is no FILL section
sitting there doing nothing. Picking up the **Connector** tool brings the same settings up
before there is a connector to select, which is what they were in the toolbar for.

### Labelling a connector

![Labelled connectors](Images/connector-labels.png)

Double-click a connector, or select it and press `F2`, and type. The words sit **in a gap cut
out of the line** rather than on top of it or behind a panel painted over it, so they read
against whatever is behind them - a coloured lane, another shape - instead of punching a white
hole in it. The gap is only as wide as the words.

The label sits in the middle of the **longest straight run** rather than halfway along the
whole line. Halfway along is very often a corner: on a route that goes out, across and down,
the middle of the journey is the bend, and a label wrapped round a corner reads as belonging to
neither part.

Drag the label to move it, and what is kept is **how far it was moved, not where it was put** -
so it stays the same distance from the run it belongs to as the shapes move and the line
re-routes beneath it. Where the label has been dragged clear of the line, the line is drawn
whole. **Edit -> Reset connector route** puts the label back along with the bends, both being
things done by hand.

A connection point that ends up facing away from the other end is used from the opposite side
instead. Pin a connector to the bottom of one shape and the top of another, then swap the two
over - reordering a lane will do it - and the line would otherwise have to double back across
both shapes to reach them. Nothing is written back, so the point you chose is still the point
you chose: put the shapes back and the original attachment returns.

Hollow caps are closed but unfilled. The shaft already stops at the base of the cap, so
nothing shows through and they read correctly whatever is behind them.

## Controls

| Input | Action |
|---|---|
| `F9` / `F10` | Fold the shapes and properties panels away |
| `Ctrl+N` / `Ctrl+O` / `Ctrl+S` / `Ctrl+Shift+S` | New, Open, Save, Save As |
| `Ctrl+E` / `Ctrl+Shift+E` | Export SVG, Export PNG (the other four are on the same submenu) |
| `Ctrl+Z` / `Ctrl+Y` (or `Ctrl+Shift+Z`) | Undo, Redo |
| `Ctrl+X` / `Ctrl+C` / `Ctrl+V` | Cut, Copy, Paste |
| `Ctrl+D` | Duplicate the selection |
| `Ctrl+A` | Select all |
| `Ctrl+,` | Preferences - theme, default formatting, grid and paper |
| `Ctrl+G` / `Ctrl+Shift+G` | Group the selection, ungroup it |
| `Ctrl+Shift+P` | Add a page |
| `Ctrl+PageUp` / `Ctrl+PageDown` | Previous page, next page |
| `Ctrl+Shift+F` / `Ctrl+Shift+B` | Bring to front, send to back |
| `Ctrl+]` / `Ctrl+[` | Bring forward, send backward |
| `Ctrl+wheel` | Zoom about the pointer |
| `Ctrl++` / `Ctrl+-` / `Ctrl+0` / `Ctrl+9` | Zoom in, out, actual size, fit page |
| Middle-drag, or hold `Space` and drag | Pan the page |
| Drag stencil onto page | Place a shape where you drop it |
| Click stencil, then click page | Place a shape at the click (a dashed ghost previews it) |
| Click a shape | Select it and bring it to the front |
| Shift-click or Ctrl-click a shape | Add it to the selection, or take it out |
| Drag on empty page | Sweep a marquee; it takes the shapes it fully encloses |
| Drag any selected shape | Move the whole selection together |
| Drag a shape | Move it. It lines up with the edges and middles of the other shapes where it comes close to one, and falls back to the grid on whichever axis nothing lined up |
| Drag a handle | Resize, snapped to the grid. On a turned shape the handles ride round with it, and the corner you grab is the corner that moves |
| Drag the round handle above a shape | Turn it about its middle; hold `Shift` to snap to 15° |
| Drag the round handle beside a shape | Move its label, which can be taken clear of the shape altogether |
| Drag the diamond on a callout's tail | Aim it. Dropped on another shape's connection point it pins there and follows that shape about |
| Drag a corner of a moved label's block | Stretch the block the words are wrapped into |
| Drag a handle on a multiple selection | Stretch the whole selection, each shape keeping its place and size in proportion |
| Connector tool, drag between shapes | Draw a connector; each end snaps to the nearest connection point |
| Drag a connector's end handle | Re-route it; drop on a shape - or within a grid step of one of its connection points - to glue, on bare page to un-glue |
| Drag a connector's corner handle | Move that bend; the segments either side keep their right angles. Drop it back on the line between its neighbours and it is taken out - the handle turns red first, so you can see it coming |
| Drag a connector's midpoint handle | Slide that segment sideways. Where it meets a shape, new bends appear rather than tearing it off |
| Double-click a bend | Take it out again, without having to drag it anywhere |
| Edit > Reset connector route | Hand the selected connectors back to the router |
| Edit > Reset label position | Put the selected shapes' labels back in the middle |
| Double-click a shape, or `F2` | Edit its label in place |
| `F4` | The data the selected shape carries |
| Text tool, click the page | Add a text box and start typing |
| Arrow keys | Nudge the selection by one grid cell, while the page has the keyboard |
| `Alt` + arrow keys | The same, from anywhere in the window - after using a panel or a toolbar box, a bare arrow belongs to whatever was touched last |
| `Delete` / `Backspace` | Delete the selection, along with any connectors glued to it |
| `Escape` | Back to the select tool, clearing the selection and any armed stencil |

## Settings

![Choosing a theme](Images/settings-theme.png)

**Edit -> Preferences** (`Ctrl+,`) holds what belongs to the person rather than to the drawing,
in three tabs: **Appearance**, **Defaults** and **Grid**. It is written to `settings.json` as
soon as it changes rather than on the way out, because an application that loses your settings
when it is closed the wrong way has not really got any.

### Themes

The theme chooses the colours the application's own chrome is drawn
in: thirteen built-in themes - Dark, Light, Solarized, Nord, Gruvbox, Dracula, Tokyo Night,
Catppuccin, and a high-contrast pair - or **Desktop**, which is to follow whatever the desktop
is doing.

Each theme is six colours, which is the whole of the app's chrome. They are the published
palettes rather than approximations of them: someone who runs Nord everywhere notices when an
application is nearly Nord.

A named theme beats the desktop, always. Someone who has picked Nord has said what they want,
and a desktop that changes underneath them is not new information - so with a theme named, the
desktop is not even asked. That matters on Omarchy, where asking means running the desktop's
own resolver in a subprocess; arrowing down the theme list should not start thirteen processes
to ignore what they all say.

The choice is applied as you move down the list, because a colour scheme cannot be judged from
its name, and it is written to `settings.json` as soon as it changes rather than on the way
out. Cancel puts back whatever was on when the dialog opened.

**The page itself is never themed.** It is paper, and it is what the SVG and PNG exports land
on; a diagram has to look the same to whoever it is sent to. Only the chrome around it
follows.

### Following the desktop

Choosing **Desktop** means taking the colours from the session, which works as well as the
session allows. There are three cases and they are genuinely different:

| | What the app can find out |
|---|---|
| **Omarchy** | A whole palette, and a file to watch, so a theme change lands while the app is running |
| **Windows, macOS** | Light or dark, asked for and announced when it changes - mapped onto the plain Light and Dark themes |
| **A bare Wayland or X11 session** | Nothing, usually. The app keeps the theme it started with |

That last row is why naming a theme exists. A compositor like Hyprland has no notion of an
application colour scheme to broadcast, so an app that only listens will never hear anything,
and until there was a way to say so this one had exactly one palette and no light mode at all.

On Omarchy the application's chrome - toolbar, panels, status bar, borders, and the selection
accent - takes its colours from the current theme, and follows a `omarchy-theme-set` while
running. `mode = "light"` also switches the Fluent controls to their light variant.

The palette is read through `omarchy-theme-color --all` rather than by parsing
`colors.toml` directly. That is the resolver every other consumer on the system uses, so the
app gets the same alias and fallback cascade as waybar and the terminal and cannot drift from
the rest of the desktop; reading the file is kept only as a fallback for when the command is
not on the path. A theme change is noticed by watching
`~/.local/state/omarchy/current/theme.name`, which needs nothing installed - unlike Omarchy's
`theme-set.d` hook directory, which would only reach the app out of process.

**The page itself stays white.** It is paper, and it is what the SVG and PNG exports land on; only the
chrome around it follows the theme.

Off Omarchy none of that runs, and the app falls back to asking Avalonia what the platform
says - which Windows and macOS answer and a bare compositor does not. Failing even that, it
keeps the dark palette it ships with.

Settings live in `settings.json` beside the saved shapes, under `%AppData%\AVASvgMaker` on
Windows and `~/.config/AVASvgMaker` elsewhere. A file that will not parse is ignored rather
than being worth refusing to start over.

### Defaults, and the trap under them

![The default formatting](Images/settings-defaults.png)

The **Defaults** tab holds the formatting a new shape is given - fill, line, weight, line
style, font, size, colour, bold and italic - and **Grid** holds the grid a window starts on
and the paper a new drawing starts on.

There are two things a "default" could mean here, and keeping them apart is the whole design.
The properties panel already sets formatting for the next shape when nothing is selected, which
is what people do while trying colours out. If that also wrote to the settings, experimenting
would quietly rewrite what the application opens with and there would be no way back to it.

So the panel's value is the session's, the settings file's is what a session *starts* from, and
they meet in exactly two places, both deliberate: **Take from the current drawing** copies the
panel into the settings, and changing a default in the dialog carries into the open session -
because changing the default fill and then finding the next shape ignores it would be a puzzle.

The paper does not work that way. It is what the *next* drawing starts on; **Page setup**
changes the one you have open. Silently resizing the open drawing would be a different promise.

### Display scale

The app **cannot** follow a display rescale while running, and says so rather than pretending.
Avalonia has no Wayland backend, so under Hyprland it runs through XWayland and takes its
scale from `AVALONIA_GLOBAL_SCALE_FACTOR`, read once at startup. Nothing reaches a running
process when the monitor is rescaled.

What it does instead is notice. `DisplayScaleWatcher` reads the scale off Hyprland's IPC
socket - a socket round trip rather than running `hyprctl` - and if it stops matching the one
the app started with, the status bar says so and suggests a restart. Half-applying the change
by rescaling the drawing alone would leave the menus, panels and text behind, which is worse
than not trying.

## AI: the chat and agents

AVASvgMaker can be driven by an AI model, in its own AI Chat or by an agent working from outside, through the
[Model Context Protocol](https://modelcontextprotocol.io). Either way the model draws with the same stencils,
connectors, layout and export a person uses, every change it makes is one undo step in the same history as yours,
and a call that fails changes nothing.

### The AI Chat

**AI › AI Chat** (`F12`) opens the chat on the right. Ask for a drawing (*"draw our office network"*, *"a swimlane of
the refund process"*) or for one from a file: *"examine src/orders.py and flowchart it for me"* reads the file (in
pieces if it's long), works out its control flow and draws it on a new page with decisions, labelled branches, loops
and exits, then looks at the page and tidies it. Each tool call shows as a line that opens to its input and result,
with the pictures the model looked at. **Undo this reply** puts the drawing back as it was before an answer;
**Timeline** lists every answer that changed something, with a picture of the page before it. **History** keeps
chats on this computer, only if you tick *Keep chat history*.

**Setup…** chooses the model:

- **Claude**, through Anthropic's API, with your own API key (`ANTHROPIC_API_KEY`, or **Key…**: kept in an owner-only
  file, only ever shown masked). Your account is billed; the chat shows the tokens and an estimated cost, and can stop
  at a budget.
- **Any OpenAI-compatible server**: Ollama (`http://localhost:11434/v1`), LM Studio (`http://localhost:1234/v1`),
  llama.cpp's server or vLLM on this computer or another on your network, with **no key** and nothing leaving your
  network; or OpenAI (`https://api.openai.com/v1`) and other cloud services (OpenRouter, Groq, Mistral, Gemini) with
  that service's key under **Key…**. **Refresh** lists the server's models. *Core tools only* gives small models a
  shorter list of tools; *Model sees pictures* sends them the page pictures.

Files the chat reads, opens, saves and exports are in its working folder: **AI › Working Folder…**, else the
drawing's own folder, else Documents. Nothing outside it can be read or written.

### Agents from outside

**AI › Allow AI Agents (MCP)** lets an agent on this computer draw in the open window; **AI › Connect an Agent…**
shows how to add it. For Claude Code:

```bash
claude mcp add avasvgmaker -- /path/to/AVASvgMaker --mcp --attach
```

Without `--attach`, `AVASvgMaker --mcp` is a server with a drawing of its own and no window (`--root FOLDER` sets
its working folder). **Connect an Agent** can also open a network door (MCP over HTTP, port 8769, with an access
token), or `AVASvgMaker --mcp --http 8769` serves one headless.

### The tools

32 tools: the drawing and its pages; `list_stencils`; `add_shapes`, `connect`, `set_shape`, `delete_shapes`,
`arrange` and `lay_out`; `add_flowchart` (a whole flowchart from nodes and edges, laid out, in one call),
`import_mermaid` and `get_mermaid`; `list_files` and `read_file` (text files in the working folder, with line
numbers); `render_page` (a picture of a page, for the model to check its work) and `export` (SVG, PDF, PNG, JPEG,
WebP, BMP, Mermaid, Visio). For longer work, as AVA Modeler has them: `batch` runs several calls as one undo step, all
or nothing, or as a dry run; `checkpoint`, `diff`, `render_checkpoint` and `restore_checkpoint`; and `get_recording`,
`save_steps` and `run_steps` keep a session's changes as a steps file with `${parameters}` to run again with other
values. In the open window, deleting most of a page's shapes asks you first. Three saved recipes (MCP prompts) give
step-by-step plans: a flowchart of a source file, an approval process and a network diagram.

Every shape now carries a lasting id (`"s12"`), saved in the file (format version 20; older files still open), so an
agent's references hold through undo, saving and opening.

## Building

### While you work

```bash
dotnet build AVASvgMaker.sln
dotnet run --project AVASvgMaker/AVASvgMaker.csproj
```

Requires the .NET 10 SDK.

### Releases

Releases are published to the
[releases page](https://github.com/Harlock123/AVASvgMaker/releases) by pushing a tag; the
same script builds them locally.

`build.sh` builds every supported target and packs each into one archive:

```bash
./build.sh                              # every target
./build.sh --version 1.2.0              # stamp a version
./build.sh --targets "win-x64 osx-arm64"
./build.sh --mode aot                   # native, this machine's OS only
```

| Target | Platform |
|---|---|
| `win-x64` | Windows, Intel and AMD |
| `win-arm64` | Windows on ARM |
| `osx-x64` | macOS, Intel |
| `osx-arm64` | macOS, Apple silicon |
| `linux-x64` | Linux, Intel and AMD |
| `linux-arm64` | Linux on ARM |

The default is a **self-contained single-file** publish: one executable per target with the
.NET runtime and Avalonia's native libraries inside it. Nothing to install, nothing beside it,
and the .NET SDK cross-publishes these from any host - so all six come out of whichever
machine you happen to be on, in about a minute. The macOS targets come out as `AVASvgMaker.app`,
an app bundle with the icon, inside the archive:

```
AVASvgMaker 1.2.0 - single build on linux

  linux-x64    building... done  (38M)
  linux-arm64  building... done  (36M)
  win-x64      building... done  (40M)
  win-arm64    building... done  (38M)
  osx-x64      building... done  (42M)
  osx-arm64    building... done  (41M)
```

Pushing a tag runs the same script in `.github/workflows/release.yml` and attaches the
archives to the release. The Windows and Linux targets are built on Linux; the macOS ones on a
`macos-15` runner, where `codesign` seals the app bundle and the Apple silicon build is started
with `--version`. Each program is checked to be one file with Avalonia's native libraries inside
(`tools/check_single_file.py`), and each Windows `.exe` to carry its icon (`tools/check_exe_icon.py`):

```bash
git tag v1.2.0 && git push --tags
```

### Native builds

`--mode aot` compiles ahead of time instead: machine code, no start-up JIT, and about a third
of the size. Two things to know before reaching for it.

**It is not a single file.** `libSkiaSharp` and `libHarfBuzzSharp` are left beside the
executable, because neither has a static build to fold in. Run the executable on its own and
it aborts before the window appears:

```
System.DllNotFoundException: Unable to load shared library 'libSkiaSharp'
```

So ship the whole archive, not the executable out of it. The script says as much after every
native build.

**It cannot cross operating systems.** The .NET native compiler refuses outright -

```
error : Cross-OS native compilation is not supported.
```

— because it needs the target platform's own linker. A Windows build needs a Windows
machine and a macOS build needs a Mac. Crossing *architectures* within one operating system
does work, but only with a cross linker installed for the other one. So `--mode aot` builds
what the machine it runs on can and says plainly what it skipped:

```
  linux-arm64  building... done  (15M)
  win-x64      skipped - ahead-of-time compilation needs a Windows machine
```

To get native builds for Windows and Linux, run the workflow by hand with the *native* option
ticked; it puts each target on a runner of its own operating system. That option builds no
macOS target, so a native macOS build is made on a Mac with `./build.sh --mode aot`.

|  | Single file | Native |
|---|---|---|
| Output | One executable | An executable **plus two native libraries** |
| Size | 36-42 MB | ~15 MB archived |
| Start-up | Unpacks on first run | Immediate |
| Every target from one machine | Yes | No |
| .NET runtime needed | No | No |

Both leave one archive per target in `dist/`. `zip` is used for Windows archives where it is
installed, falling back to Python and then to `tar`.

## The user guide

`USERGUIDE.md` is the guide for someone using the app rather than reading about it: what the
window holds, how to draw, connect, format, arrange and export, and a keyboard reference. It
repeats what this README says about the interface and leaves out everything it says about the
insides.

`USERGUIDE.pdf` is generated from it and kept in the repository, so anyone wanting the guide
has it without building anything:

```bash
./make-guide.sh
```

Edit the Markdown; never the PDF. **A change to the app wants a line in `USERGUIDE.md` and the
script run again** - which is the whole reason the guide is a file in the repository rather
than a document somewhere else.

It renders with Skia, in a small tool of its own under `Tools/`, rather than by way of a
browser or a TeX distribution: the guide has to be rebuildable by anyone with the .NET SDK and
nothing else. The tool understands only as much Markdown as the guide uses - headings,
paragraphs, bullets, tables, pictures, code blocks, and bold, italic and code spans - and
passes anything else through as text rather than guessing.

## Tests

```bash
dotnet test AVASvgMaker.Tests
```

Over five hundred tests, a few seconds to run. They live in a project of their own, which is not merely
absent from the shipped binaries but invisible to the build that makes them: `build.sh` and the
release workflow publish `AVASvgMaker/AVASvgMaker.csproj` by name and never see the test
project at all. The release job will not run until they pass.

They run **headless**, through `Avalonia.Headless`, which means they drive the real window, the
real canvas and real pointer events with no display attached. A drag test presses, moves and
releases; the code under test cannot tell the difference. Calling the method a drag would have
called would prove considerably less - most of the bugs found while building this were in the
wiring between the gesture and the method, not in the method.

What they are there to hold on to:

| | |
|---|---|
| **The file format** | Every version that has ever been written is loaded and checked. A format bug is the one thing a user cannot work around |
| **Things that fail silently** | A PDF page at the wrong physical size still looks right on screen and only misbehaves at the printer. A BMP is checked to be exactly the size it said it would be |
| **Arithmetic with an anchor** | Stretching a selection keeps its anchored corner still and does not compound over a drag; lane shares divide a pool exactly, with the last lane landing on its edge |
| **Every shape at once** | All ninety-odd kinds are asked for their connection points, and each is checked to be on that shape's outline - inside half a unit in, outside half a unit out |
| **Routing settling** | The same page routed six times gives the same answer, and a reloaded file routes as it did when saved. Routes that never settle would be worse than routes that overlap |
| **Other people's files** | The Visio tests build their own `.vsdx` by hand, so what each is about - a shape that restates one number of what it inherits, a child answering to a shape inside its parent's master - is on the page next to the assertion, and a drawing goes out to `.vsdx` and comes back checked shape by shape |

The suite grew out of the scaffolding used to build each feature, which until now was written,
run, and deleted. Keeping it is the difference between having tested something once and being
able to tell whether it still works.

## Project layout

```
AVASvgMaker/
  Models/     Shape classes - each knows its own geometry and its SVG element
    DiagramShape.cs      Abstract base: bounds, fill/stroke, text wrapping, render, hit test, SVG
    PolygonShape.cs      Base for straight-edged shapes
    PathShape.cs         A shape carrying an outline of its own, as imported SVG and Visio do
    ConnectorShape.cs    Gluing, connection ports, end caps, and the routed path
    TextBoxShape.cs      Borderless text, with a dashed guide while empty
    EndCapStyle.cs       None, Arrow, OpenArrow, Dot, Diamond
    Stencil.cs           One catalogue entry: name, category, outline
    StencilCatalogue.cs  All 167 stencils
    Chip.cs              The pinouts, from the datasheets, and the two packages
    Gate.cs              The ANSI gate bodies, written in the unit square
    GateShape.cs         A gate: a lead and a connection point per input, and the output
    ChipShape.cs         A chip package: a leg and a named connection point per pin
    ContainerShape.cs    Pools, lanes and grouping boxes
    StencilPath.cs       The unit-square path language, to geometry and to SVG
    StencilShape.cs      Draws a shape from a catalogue outline
    CalloutShape.cs      A bubble with a tail that can be aimed, and pinned to another shape
    ShapeStyle.cs        Fill, line and text formatting, and the defaults for new shapes
    StrokeStyle.cs       Solid, Dashed, Dotted
    TextVerticalAlign.cs Where a label sits down its shape
    ShapeFactory.cs      Kind -> shape, the stencil list, and display names
    PageSize.cs          The paper presets, and matching a size back to one
  Engine/     Document state, with no UI dependencies
    DiagramDocument.cs   Pages, page size, z-ordered shape list, hit testing, clamping, change events
    DiagramPage.cs       One page: a name, its paper, its furniture and the shapes on it
    PageFurniture.cs     The watermark, header and footer a page draws for itself
    DiagramFile.cs       The native .avadiag format - on-disk records, read and write
    ShapeClipboard.cs    Copy and paste, carried as the same JSON
    ShapeArranger.cs     Aligning, spacing, matching sizes and drawing order
    ConnectorRouter.cs   Right-angle routing around obstacles
    OmarchyTheme.cs      Reads the desktop palette and watches for a theme change
    DisplayScaleWatcher.cs  Notices the compositor rescaling the display
    UndoStack.cs         Snapshot history, and the modified flag that follows it
    GridSettings.cs      Grid visibility, size and snapping maths
    StencilLibrary.cs    The shapes you saved yourself, and the file they live in
    Preferences.cs       The settings that outlast a session, and the file they live in
    SvgExporter.cs       Document -> SVG document
    SvgImporter.cs       SVG document -> a page of shapes, and what it could not take
    SvgPathData.cs       An SVG path made absolute, arcs and all, in the stencil language
    RasterExporter.cs    Document -> PNG, JPEG, WebP or BMP, at a chosen scale
    RasterFormat.cs      The four picture formats, and what each one is called
    PdfExporter.cs       Document -> a vector PDF page
    MermaidExporter.cs   A page -> a Mermaid flowchart, meaning rather than layout
    VisioFormat.cs       The units, origin and namespaces a .vsdx is written in
    VisioImporter.cs     .vsdx -> pages of shapes, masters and glue resolved
    VisioExporter.cs     Document -> a .vsdx package, every page in the one file
  Views/      Controls that draw themselves
    DrawingCanvas.cs     The page: grid, shapes, tools, selection, connectors, label editing
    ToolboxPanel.cs      The stencil strip, and the drag source
    ShapePreview.cs      A stencil thumbnail
    FragmentPreview.cs   A thumbnail of a saved shape - the shapes themselves, scaled
    ColorSwatchPicker.cs A colour button and palette that only reports real choices
    ConfirmDialog.cs     A three-way prompt, since Avalonia has no message box
    TextPromptDialog.cs  One line of text, for renaming a page
    PageTabStrip.cs      The page tabs along the bottom of the drawing area
    RulerStrip.cs        The scale along the top and down the side
    PageSetupDialog.cs   Paper size, orientation, and fit-to-drawing
    RasterExportDialog.cs  Export scale and quality, and the pixel size it comes to
    ShapeDataDialog.cs   The fields a shape carries, to fill in
    PageFurnitureDialog.cs  The watermark, header and footer for a page
    MermaidDialog.cs     The page as Mermaid, coloured, to read and copy
    SettingsDialog.cs    The application's own settings, starting with the theme
    ThemeCatalogue.cs    The themes the app ships with, and which palette wins

packages/                SyntaxColorizer 1.1.0, until that version is on nuget.org
nuget.config             Points at packages/ as well as nuget.org, for the same reason
AVASvgMaker.Tests/       The regression suite - headless, and no part of a release build
Tools/GuideBuilder/      Turns USERGUIDE.md into USERGUIDE.pdf
USERGUIDE.md             The guide for using the app; the PDF is generated from it
make-guide.sh            Rebuilds USERGUIDE.pdf
build.sh                 Builds every target it can, and explains the rest
.github/workflows/       Runs the tests, then builds all six on a runner of each operating system
Images/                  Screenshots used above
    AppTheme.cs          The live chrome palette, held as brushes
  MainWindow.axaml       Toolbar, 1:3 toolbox/page split, status bar
```

### Notes on the implementation

- `DrawingCanvas` is a `Decorator` rather than a plain `Control` so it can host the inline
  label editor as a real `TextBox` - `Panel.Render` is sealed in Avalonia 11, so a panel
  cannot be used for a control that draws itself.
- Word wrapping is done in `DiagramShape.WrapText` rather than by `FormattedText`, so the
  line breaks drawn on screen are the same ones written into the exported `<tspan>`s.
- Dash lengths are multiples of the stroke width, so a dashed line keeps its proportions as
  the weight changes. The SVG side multiplies them back out into user units, so exports match
  what is on screen.
- A fully transparent colour exports as `fill="none"`, not as the colour underneath the alpha -
  which would otherwise have turned a hollow shape white.
- `ColorSwatchPicker` raises its event *only* when someone chooses a colour, never when its
  `Color` is set from code. The properties panel pushes the selection's colours into these
  controls constantly, and a control that reported those as changes would apply them straight
  back onto the drawing. Avalonia's own `ColorPicker` fires on any change, which made exactly
  that mistake possible - and it needs its own theme dictionary included to render at all.
- Formatting that changes nothing is not an edit: it neither dirties the document nor takes a
  step in the undo history.
- The panel follows `DiagramDocument.Changed`, not just selection changes, so it cannot drift
  from the page when something else does the editing - the connector toolbar, undo, paste, or
  a file being opened. That is one subscription rather than a call at every mutation site,
  which is the kind of thing that rots as sites are added.
- A stencil can carry formatting as part of what it *is*, rather than as a choice the user
  makes: a BPMN end event is a thick circle and a group is a dashed hollow outline, and
  getting those wrong would make the shape mean something else. It is applied after the
  properties panel's own formatting, and can still be overridden afterwards.
- A stencil with no outline draws only its stroked detail - the annotation bracket is all
  line and no body - but still hit tests across its whole box, so it can be clicked.
- A stencil's outline can hold several closed figures: the thought bubble's trailing circles
  are part of the fill rather than stroked detail, which is why they are filled in.
- The stencil path language supports M, L, C, Q and Z, absolute only. Arcs are deliberately
  left out: every curve in the catalogue is expressible as a bezier, and leaving them out
  keeps the parser small enough to be obviously correct.
- The toolbox filter follows the search box's *property change* rather than `TextChanged`, so
  it works whether the box is typed into or set from code - which is also what makes it
  testable.
- Serialisation is generated at build time rather than discovered by reflection. That is what
  lets the file format survive ahead-of-time compilation: a reflection-based serialiser has
  nothing left to reflect over once the trimmer has been through it.
- The chrome palette is held as brush *instances*, not colours. XAML binds to them with
  `{x:Static}` and the hand-drawn views hold the same objects, so a theme change repaints by
  setting each brush's colour - nothing is rebound, and no control needs to know a theme
  exists.
- The side panels are docked rather than proportional. A proportional panel cannot really
  fold away, and folding is what makes the page usable on a small screen. The thin toggle
  strip stays behind when a panel is folded, with its arrow turned round.
- Aligning and spacing skip connectors: a connector's position comes from the shapes it is
  glued to, so moving one directly would be undone on the next repaint. Selecting a connector
  along with some shapes is fine - the shapes line up and the connector follows them.
- Distributing evens out the *gaps* between shapes rather than their centres, which reads
  better when the shapes are different sizes, and holds the two outermost shapes still.
- Make same size takes the shape selected **last** as the reference, as Visio does.
- Every arrange command reports whether it changed anything, so one that would do nothing
  costs neither an undo step nor a dirty flag.
- Line weight is written in exactly one place, `SetStrokeThickness`. The connector toolbar's
  weight box and the panel's are two views of one setting; before they were two writers of one
  field, and changing either left the other showing something stale.
- Glue clips a connector to the shape's *bounding box*, not to its outline. For a rectangle
  that is exact; for an ellipse or diamond the line stops slightly outside the curve. An end
  pinned to a connection point does not have this problem, since the point is exact.
- Routing inflates each obstacle by the clearance and builds a lattice from their edges, the
  terminals, and the midpoints between those - which puts a candidate lane down every gap.
  A* then walks it, paying a penalty per corner so it prefers the straightest route rather
  than merely the shortest. Comparisons are strict, so a route may run along an inflated
  edge: exactly the clearance away from the shape itself.
- A* is free to return any of several equally cheap routes, and tends to pick one whose bends
  hug an end. A centring pass afterwards slides each interior segment toward the midpoint
  between its neighbours, as far as the obstacles allow, so a jog sits in the middle of the
  gap it crosses. It never slides a segment into a shape: each candidate position is checked
  against the obstacles first, and it falls back to the position A* chose.
- Dragging a bend freezes the current route as `ConnectorShape.Waypoints`, and from then on
  the connector keeps those bends instead of routing itself - the ends still follow their
  shapes. Edit > Reset connector route clears them.
- Editing keeps right angles by construction. Moving a bend brings the neighbouring bend
  along; a neighbouring *end* cannot move, because it is pinned to a shape, so a new bend is
  inserted beside it to take up the change instead. Sliding a segment works the same way,
  which is why sliding the one segment of a straight run turns it into three. Redundant
  points - duplicates, and bends that end up in line with their neighbours - are dropped
  after every edit, so the route does not accumulate junk.
- Routes are refreshed on every repaint, but each connector hashes the geometry it depends on
  and only pays for the search when something has actually moved. A page of 24 shapes and 12
  routed connectors costs about 8 ms to route from cold and effectively nothing thereafter.
- When no route exists - a shape hemmed in on all sides - the router falls back to a plain
  elbow rather than drawing nothing.
- The title bar shows the file name with a `*` while there are unsaved changes, and closing,
  opening or starting a new document prompts before discarding them.
- Undo works by snapshotting the whole document rather than by inverting each operation.
  Every edit is already serialisable, so a snapshot costs a few kilobytes and cannot drift
  out of step with the editor the way hand-written inverses do. `DiagramDocument.BeginBatch`
  groups a compound edit - deleting a shape along with its connectors - into one step.
- Because a restore rebuilds every shape, **no shape reference survives an undo**. Anything
  holding one - the selection, the inline editor's target, an in-flight drag - is restored by
  index or dropped in `DrawingCanvas.CancelInteraction`.
- A tab is dragged by moving the control through the panel rather than by drawing an
  insertion marker, so what you see during the drag is the arrangement you will get. Two
  things fall out of that. The pointer is captured by the strip and not by the tab, because a
  tab is taken out of the panel and put back at every swap and a control that leaves the
  visual tree loses its capture. And the capture is taken when the drag starts rather than
  when the button goes down, because capturing on the press would stop the second press of a
  double-click from reaching the tab that wants it for renaming.
- Pages are a list on the document, and both `Shapes` and `PageWidth`/`PageHeight` read
  through to the current page rather than being fields of their own. That is what keeps the
  canvas, the arranger, the clipboard and the picture exporters unaware that a document has
  more than one page, or that its pages can be different sizes: they ask the document and get
  the page in front of the user. Only the PDF writer needs the others, and it asks for a page
  by name - `Refresh(page)` to bring it up to date, which switches without raising the events
  a real page turn would, and then the page's own `Width` and `Height` to size it.
- The clipboard is the file format with a subset of the shapes, which is what makes pasted
  shapes real copies rather than shared references. A connector copied without the shape it
  was glued to keeps its position: `DiagramFile` freezes such an end at its resolved point
  rather than writing a stale anchor.
- The marquee takes what it fully encloses, as Visio does, so you can sweep past a large
  background shape without picking it up.
- Zoom is a transform pushed in `DrawingCanvas.Render`, with the control sized to the scaled
  page so the surrounding `ScrollViewer` provides panning and scrollbars for free. Pointer
  positions go through `ToPage`, and everything drawn inside the transform is in page units.
- Chrome does not scale with the drawing: grid lines, selection outlines and handles are
  drawn with pens of `1 / Zoom` page units so they stay a constant width on screen, and
  handles keep a constant grabbable size. Shape strokes *do* scale, because they are part of
  the drawing. Minor grid lines are dropped below about 4 screen pixels apart, where they
  would otherwise merge into a grey wash.
- Clicking a thin connector uses a tolerance expressed in screen pixels and converted to page
  units, so a line stays as easy to hit at 25% as at 400%.
- The label editor is a real control in an untransformed overlay, so it is placed in control
  coordinates and given a `ScaleTransform` by hand.
- Moving is done with `DiagramShape.Translate`, never by assigning `Bounds`. A connector's
  bounds are *derived* from the shapes it is glued to, so they shift on their own as those
  shapes move and cannot be used as a fixed point to measure a move from. `Translate` also
  leaves glued ends alone, since the shape already positions them.
- Handles are offered for a selection of one, and for a selection of several as one box round
  the lot. A connector is the exception: selected on its own it shows its ends, bends and
  segment midpoints instead of a resize box.
- The rulers take their position from the canvas, not from the scroll offset. The page is
  centred in the workspace while it is smaller than the window, so where a page coordinate
  lands on screen depends on the layout as much as on the scrolling; asking the canvas where it
  is gets both at once and cannot drift out of step with it.
- A smart guide beats the grid, and the grid catches whichever axis no other shape had anything
  to say about. Snapping and drawing are worked out together in one pass, so the line shown and
  the line snapped to cannot disagree - which is the failure that makes guides untrustworthy.
- Connectors avoid each other by paying a penalty per unit of company kept, not by treating
  one another as obstacles. An obstacle can make a route impossible, and a connector with
  nowhere to go is worse than one drawn alongside its neighbour; a penalty degrades instead,
  taking the crowded corridor only when there is no other.
- Stretching a selection maps every shape out of the box the shapes started in, and the
  starting bounds are captured once when the drag begins rather than read off the shapes each
  time. Read them each time and every pointer move would scale what the last move already
  scaled, so the drag would run away exponentially instead of tracking the pointer.
- The handles of a multiple selection sit on the plain union of the shapes, while the dashed
  outline is drawn a few pixels outside it so as not to lie on top of them. Putting the handles
  on the inflated box instead is the obvious thing to do and is quietly wrong: the stretch then
  works out of a box five pixels larger than the shapes, so the anchored corner creeps and the
  scale comes out slightly short.
- A connector in a stretched selection has no bounds to set - its ends and bends are its
  geometry - so those are mapped instead, and an end glued to a shape is left alone, since the
  shape it is stuck to is already moving it.
- A connection point is found by walking out from the middle of the shape to the edge of its
  box and halving until the outline is crossed, asking the shape's own geometry each time
  whether the point is still inside. Twenty halvings put it within a thousandth of a unit.
  Solving it properly would mean a different intersection for rectangles, ellipses, polygons
  and beziers, and then the stencil path language on top - ninety-odd outlines, no two the
  same - whereas halving is one piece of code that treats them all alike. The result is cached
  against the bounds it was worked out for, because the router asks for these constantly.
- A bend is removed by dropping it where it stops bending anything - within a few pixels of
  the straight line between its neighbours - rather than by dragging it far away. Far away is
  how a bend is *placed*, so that gesture was not available; near the line it is doing nothing,
  which makes removing it there the only reading that does not fight the way bends are shaped.
  The router already dropped exactly collinear points, but only to within a rounding error and
  with nothing on screen to say so; the drop has a real tolerance and colours the handle while
  it is in range.
- A lane's height is stored as a share rather than a height because the pool, not the lane,
  decides the geometry. A stored height would have to be rewritten every time the pool was
  resized, and would drift out of step the moment one of those rewrites was missed; shares are
  simply divided afresh on every layout. Lane boundaries are computed from a running total of
  the shares rather than by stacking heights up, so the last lane lands exactly on the bottom
  of the pool whatever the shares round to.
- Raster export calls each shape's own `Render` into a `RenderTargetBitmap`, rather than
  screenshotting the canvas. That is why the grid, the selection and the workspace are absent
  without anything having to be hidden first: the chrome lives in `DrawingCanvas.Render`, not
  in the shapes. Scale is carried as the bitmap's DPI, so the drawing is emitted in page units
  and comes out crisp at 4x instead of enlarged.
- The four picture formats share that render and part company only at the last step. Of the
  thirteen formats Skia names, exactly three have an encoder compiled in - PNG, JPEG and WebP.
  The rest, BMP among them, can be read but not written.
- So `RasterExporter` writes the BMP itself: a 24-bit bottom-up BITMAPINFOHEADER, rows padded
  to four bytes, the DPI recorded as pixels per metre. It copies one row at a time out of the
  bitmap, because a whole 4x page held twice over runs to hundreds of megabytes. The page is
  painted opaque white before anything else is drawn, so there is no alpha to drop and nothing
  to un-premultiply - the BMP comes out pixel-identical to the PNG.
- PDF goes through the same shapes and the same `Render`, so it too has no rendering path of
  its own: `DrawingContextHelper.RenderAsync` plays an Avalonia visual into a Skia canvas, and
  `SKDocument` writes that canvas into the file. Two things about it are worth knowing, since
  both are silent when wrong. `RenderAsync` installs its own transform and discards whatever
  the canvas was carrying, so the pixels-to-points scale has to be pushed inside the visual's
  own `Render`. And Skia's `RasterDpi` metadata divides the whole page by itself - setting it
  to 300 shrinks the drawing to 24% and nothing complains - so it is left at its default. The
  page size is asserted in the tests, because a wrongly scaled page still looks perfectly
  right on screen and only misbehaves when printed.

## Not yet implemented

Nothing outstanding. The list that used to live here - font and alignment, connection points on
outlines, custom stencils, removing a bend by dragging it, connectors avoiding each other,
grouping and group resize, rulers, margins, smart guides, lane heights, multiple pages - has
been worked through.

Where it would go next, if it went anywhere:

- Confirmation that what the Visio exporter writes opens in Visio itself. Until someone has
  opened one, the repository description says the app *reads* .vsdx and lists writing it among
  the exports, rather than claiming a round trip nobody has watched work. Worth rewording once
  it is confirmed
- A themed fill, which needs Visio's quick-style matrix rather than only its colours
- A mapping between Visio's gallery of line ends and the twelve here, which needs a drawing
  that actually uses them to work out which of its numbers is which shape
- Which way round Visio measures a gradient's angle is not something that can be settled
  without Visio to look at. It follows the shape-rotation convention, so if it is wrong it is
  wrong in one place and by one sign
- Anything that treats the data as data - a report, a filter, colouring a shape by a field's
  value. The fields are carried and shown; nothing yet reasons about them

## License

MIT - see [LICENSE](LICENSE).
