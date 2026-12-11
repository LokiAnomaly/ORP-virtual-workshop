(() => {
  const button=document.getElementById('hamburger-btn');
  const menu=document.getElementById('mobile-nav');
  if(!button||!menu)return;
  const close=()=>{button.classList.remove('active');menu.classList.remove('active');button.setAttribute('aria-expanded','false');document.getElementById('main-nav')?.classList.remove('menu-open');};
  button.addEventListener('click',()=>{const open=!menu.classList.contains('active');button.classList.toggle('active',open);menu.classList.toggle('active',open);button.setAttribute('aria-expanded',String(open));document.getElementById('main-nav')?.classList.toggle('menu-open',open);});
  menu.querySelectorAll('a').forEach(a=>a.addEventListener('click',close));
  document.addEventListener('keydown',e=>{if(e.key==='Escape')close();});
  const progress=document.querySelector('.scroll-progress');
  const update=()=>{if(!progress)return;const max=document.documentElement.scrollHeight-innerHeight;progress.style.transform='scaleX('+ (max>0?scrollY/max:0)+')';};
  addEventListener('scroll',update,{passive:true});addEventListener('resize',update);update();
})();