import { AngularEditorConfig, AngularEditorModule } from "@kolkov/angular-editor";
import { CommonModule } from "@angular/common";
import { Component, EventEmitter, Input, Output, forwardRef } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from "@angular/forms";

@Component({
  selector: "app-text-editor",
  standalone: true,
  imports: [CommonModule, FormsModule, AngularEditorModule],
  templateUrl: "./text-editor.component.html",
  styleUrl: "./text-editor.component.css",
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => TextEditorComponent),
      multi: true,
    },
  ],
})
export class TextEditorComponent implements ControlValueAccessor {
  @Input() htmlContent = "";
  @Output() contentChanged = new EventEmitter<string>();

  config: AngularEditorConfig = {
    editable: true,
    spellcheck: true,
    height: "15rem",
    minHeight: "5rem",
    placeholder: "Enter text here...",
    translate: "no",
    defaultParagraphSeparator: "p",
    defaultFontName: "Arial",
    toolbarHiddenButtons: [
      [
        "strikeThrough",
        "subscript",
        "superscript",
        "insertImage",
        "insertVideo",
        "indent",
        "outdent",
        "link",
        "unlink",
        "textColor",
        "backgroundColor",
        "HTMLCode",
        "toggleEditorMode",
      ],
      ["removeFormat"],
    ],
  };

  private onChange = (value: string) => {};
  private onTouched = () => {};

  // From parent form
  writeValue(value: string): void {
    const cleaned = (value || "").replace(/<p><br><\/p>/gi, "").trim();
    this.htmlContent = cleaned;
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  setDisabledState?(isDisabled: boolean): void {
    // Optional: You can handle disabled state here
  }

  onContentChange(value: string): void {
    this.htmlContent = value;
    this.onChange(value); // propagate to form
    this.onTouched(); // mark as touched
    this.contentChanged.emit(value); // still emit for external use
  }
}
