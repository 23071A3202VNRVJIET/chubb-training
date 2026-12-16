import { ApplicationConfig } from '@angular/core';

import {
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';

import { loggingInterceptor } from './logging-interceptor/logging-interceptor';
import { headerInterceptor } from "./header-interceptor/header-interceptor";
import { errorInterceptor } from './error-interceptor/error-interceptor';
export const appConfig: ApplicationConfig = {

  providers: [

    provideHttpClient(

      withInterceptors([loggingInterceptor,headerInterceptor,errorInterceptor])

    )

  ]

};