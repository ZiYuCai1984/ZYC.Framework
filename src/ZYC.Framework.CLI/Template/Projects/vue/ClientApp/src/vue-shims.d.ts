// Lets editors that run the plain TypeScript language service (for example Visual Studio) resolve .vue imports.
// vue-tsc, which the build runs, reads the .vue files themselves and does not need this declaration.
declare module '*.vue' {
  import type { DefineComponent } from 'vue'

  const component: DefineComponent
  export default component
}
