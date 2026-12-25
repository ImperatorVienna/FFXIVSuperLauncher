'use strict';
const { contextBridge, ipcRenderer } = require('electron');
contextBridge.exposeInMainWorld('windowFrame', {
  control: action=>ipcRenderer.invoke('frame:control',action),
  observe: callback=>{ipcRenderer.on('frame:state',(_,state)=>callback(state));}
});
// Named local operations only. Saved secrets are read only on an explicit credential-editor request.
contextBridge.exposeInMainWorld('launcherBridge', Object.freeze({
  showSteamKeyboard: value => ipcRenderer.invoke('launcher:steam-keyboard',value),
  captchaLayout: value => ipcRenderer.invoke('launcher:captcha-layout',value),
  snapshot: () => ipcRenderer.invoke('launcher:snapshot',{}),
  completeSetup: value => ipcRenderer.invoke('launcher:setup.complete',value),
  clearBrowserCache: () => ipcRenderer.invoke('launcher:maintenance.browser-cache',{}),
  cleanLauncher: value => ipcRenderer.invoke('launcher:maintenance.clean',value),
  readAbout: () => ipcRenderer.invoke('launcher:about.read',{}),
  openAbout: value => ipcRenderer.invoke('launcher:about.open',value),
  readNotice: value => ipcRenderer.invoke('launcher:about.notice',value),
  installDesktop: () => ipcRenderer.invoke('launcher:desktop.install',{}),
  readLauncherUpdate: value => ipcRenderer.invoke('launcher:updates.read',value),
  openLauncherRelease: value => ipcRenderer.invoke('launcher:updates.open',value),
  installLauncherUpdate: value => ipcRenderer.invoke('launcher:updates.install',value),
  quitForUpdate: operationId => ipcRenderer.invoke('launcher:quit-for-update',operationId),
  readOfficial: value => ipcRenderer.invoke('launcher:official.read',value),
  openOfficial: value => ipcRenderer.invoke('launcher:official.open',value),
  applyPreferences: value => ipcRenderer.invoke('launcher:preferences.update',value),
  listAccounts: value => ipcRenderer.invoke('launcher:accounts.list',value),
  readAccount: value => ipcRenderer.invoke('launcher:accounts.read',value),
  saveAccount: value => ipcRenderer.invoke('launcher:accounts.save',value),
  readPluginRepositories: value => ipcRenderer.invoke('launcher:plugins.repositories.read',value),
  savePluginRepositories: value => ipcRenderer.invoke('launcher:plugins.repositories.save',value),
  readPlugins: value => ipcRenderer.invoke('launcher:plugins.read',value),
  pluginSources: value => ipcRenderer.invoke('launcher:plugins.sources',value),
  startPluginOperation: value => ipcRenderer.invoke('launcher:plugins.start',value),
  readCompatibility: () => ipcRenderer.invoke('launcher:compatibility.read',{}),
  applyCompatibility: value => ipcRenderer.invoke('launcher:compatibility.update',value),
  diagnoseCompatibility: () => ipcRenderer.invoke('launcher:compatibility.diagnose',{}),
  chooseProtonScript: () => ipcRenderer.invoke('launcher:choose-proton'),
  startOperation: value => ipcRenderer.invoke('launcher:operations.start',value),
  pollOperation: value => ipcRenderer.invoke('launcher:operations.poll',value),
  clearOperationLog: value => ipcRenderer.invoke('launcher:operations.clear-log',value),
  cancelOperation: value => ipcRenderer.invoke('launcher:operations.cancel',value),
  replyOperation: value => ipcRenderer.invoke('launcher:operations.reply',value),
  chooseClientDirectory: () => ipcRenderer.invoke('launcher:choose-client'),
  finishLaunch: operationId => ipcRenderer.invoke('launcher:finish-launch',operationId)
}));
