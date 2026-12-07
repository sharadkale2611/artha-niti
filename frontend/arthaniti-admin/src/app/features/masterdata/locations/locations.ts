import { Component } from '@angular/core';

import { StateList } from '../states/pages/state-list/state-list';

import { CityList } from '../cities/pages/city-list/city-list';

@Component({
  selector: 'app-locations',
  standalone: true,

  imports: [
    StateList,
    CityList
  ],

  templateUrl: './locations.html',
  styleUrls: ['./locations.css']
})
export class Locations {

}