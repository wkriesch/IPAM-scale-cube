import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SectionListComponent } from './features/sections/section-list/section-list.component';
import { SubnetListComponent } from './features/subnets/subnet-list/subnet-list.component';

const routes: Routes = [
  { path: 'sections', component: SectionListComponent },
  { path: 'subnets', component: SubnetListComponent },
  { path: '', redirectTo: '/sections', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
