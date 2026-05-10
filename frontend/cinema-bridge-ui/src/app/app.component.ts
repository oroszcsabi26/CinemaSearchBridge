import { Component } from '@angular/core';
import { TitleLookupPanelComponent } from './title-lookup-panel/title-lookup-panel.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [TitleLookupPanelComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
}
