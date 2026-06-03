
const currentPage = location.pathname.split('/').pop();
console.log(currentPage)
document.querySelectorAll('.nav-item-link').forEach(link => {
 
  if (link.getAttribute('href') === currentPage) {
    link.classList.add('active');
  }
  else{
    link.classList.remove('active')
  }
});

