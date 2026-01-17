import { Component, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-url-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './url-form.html',
  styleUrls: ['./url-form.scss']
})
export class UrlForm {
  @Output() createUrl = new EventEmitter<string>();

  urlForm: FormGroup;
  submitted = false;

  constructor(private formBuilder: FormBuilder) {
    this.urlForm = this.formBuilder.group({
      originalUrl: ['', [Validators.required, Validators.pattern(/^https?:\/\/.+/)]]
    });
  }

  get f() {
    return this.urlForm.controls;
  }

  onSubmit(): void {
    this.submitted = true;

    if (this.urlForm.invalid) {
      return;
    }

    this.createUrl.emit(this.urlForm.value.originalUrl);
    this.urlForm.reset();
    this.submitted = false;
  }
}