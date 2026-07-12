import { createRouter, createWebHashHistory } from 'vue-router';  






import TeslaShoulderComponent  from '../components/TeslaShoulder.vue'; 


const routes = [ 
  {  
    path: '/',  
    name: 'TeslaShoulder',  
    component: TeslaShoulderComponent   
  } 


];  

const router = createRouter({  
  history: createWebHashHistory(),  
  routes  
});  

export default router;