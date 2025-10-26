// pipes/safe-url.pipe.ts
import { Pipe, PipeTransform } from '@angular/core';
import { DomSanitizer, SafeUrl } from '@angular/platform-browser';

@Pipe({
  name: 'qrCodeUrl'
})
export class QrCodeUrlPipe implements PipeTransform {
  constructor(private sanitizer: DomSanitizer) {}

  transform(base64: string): SafeUrl {
    if (!base64) return '';
    return this.sanitizer.bypassSecurityTrustUrl(`data:image/png;base64,${base64}`);
  }
}