    /* =========================================================
FILE : style.css
========================================================= */

*{
  margin:0;
  padding:0;
  box-sizing:border-box;
}

body{
  font-family:'Poppins', sans-serif;
  background:#f5f7fb;
  overflow-x:hidden;
}

/* ================= NAVBAR ================= */

.navbar{
  width:100%;
  position:absolute;
  top:0;
  left:0;

  display:flex;
  justify-content:space-between;
  align-items:center;

  padding:25px 80px;
  z-index:1000;
}

.logo{
  color:white;
  font-size:32px;
  font-weight:700;
}

.nav-links{
  display:flex;
  list-style:none;
}

.nav-links li{
  margin-left:35px;
}

.nav-links a{
  color:white;
  text-decoration:none;
  font-size:18px;
  transition:0.3s;
}

.nav-links a:hover{
  color:#ffd166;
}

/* ================= HERO ================= */

.hero-section{
  height:100vh;

  background:
  url('https://images.unsplash.com/photo-1501785888041-af3ef285b470');

  background-size:cover;
  background-position:center;
}

.hero-overlay{
  width:100%;
  height:100%;

  background:
  linear-gradient(
    rgba(0,0,0,0.5),
    rgba(0,0,0,0.6)
  );

  display:flex;
  justify-content:center;
  align-items:center;
}

.hero-content{
  text-align:center;
  color:white;
  width:80%;
  max-width:900px;
}

.hero-content h1{
  font-size:75px;
  line-height:1.2;
  margin-bottom:25px;
}

.hero-content p{
  font-size:22px;
  margin-bottom:35px;
}

.hero-content button{
  padding:18px 45px;
  border:none;
  border-radius:50px;

  background:#ff6b35;
  color:white;

  font-size:18px;
  font-weight:600;

  cursor:pointer;
  transition:0.4s;
}

.hero-content button:hover{
  transform:translateY(-5px);
  background:#ff5722;
}

/* ================= BOOKING PAGE ================= */

.booking-nav{
  background:#0f172a;
  position:relative;
}

.booking-hero{
  height:55vh;

  background:
  linear-gradient(
    rgba(0,0,0,0.5),
    rgba(0,0,0,0.6)
  ),

  url('https://images.unsplash.com/photo-1488646953014-85cb44e25828');

  background-size:cover;
  background-position:center;

  display:flex;
  justify-content:center;
  align-items:center;
}

.booking-hero-text{
  text-align:center;
  color:white;
}

.booking-hero-text h1{
  font-size:60px;
}

.booking-hero-text p{
  font-size:22px;
  margin-top:15px;
}

/* ================= FORM ================= */

.booking-container{
  display:flex;
  justify-content:center;
  padding:80px 20px;
}

.booking-card{
  width:100%;
  max-width:650px;

  background:white;

  padding:45px;
  border-radius:20px;

  box-shadow:0 10px 40px rgba(0,0,0,0.15);
}

.booking-card h2{
  text-align:center;
  margin-bottom:35px;

  color:#0f172a;
  font-size:32px;
}

.input-group{
  position:relative;
  margin-bottom:30px;
}

.input-group input,
.input-group select{
  width:100%;

  padding:16px;
  border:2px solid #dcdcdc;
  border-radius:10px;

  outline:none;
  font-size:16px;
  background:none;
}

.input-group label{
  position:absolute;
  top:15px;
  left:16px;

  color:#777;
  pointer-events:none;

  transition:0.3s;
  background:white;
  padding:0 6px;
}

.input-group input:focus,
.input-group select:focus{
  border-color:#2563eb;
}

.input-group input:focus + label,
.input-group input:valid + label,
.input-group select:focus + label,
.input-group select:valid + label{
  top:-10px;
  left:12px;

  font-size:13px;
  color:#2563eb;
}

.book-btn{
  width:100%;

  padding:16px;

  border:none;
  border-radius:10px;

  background:#2563eb;
  color:white;

  font-size:18px;
  font-weight:600;

  cursor:pointer;
  transition:0.3s;
}

.book-btn:hover{
  background:#1d4ed8;
}

/* ================= DESTINATION CARDS ================= */

.places-section{
  display:flex;
  justify-content:center;
  gap:30px;
  flex-wrap:wrap;

  padding:20px 40px 80px;
}

.place-card{
  width:320px;
  background:white;

  border-radius:18px;
  overflow:hidden;

  box-shadow:0 10px 30px rgba(0,0,0,0.12);

  transition:0.4s;
}

.place-card:hover{
  transform:translateY(-10px);
}

.place-card img{
  width:100%;
  height:220px;
  object-fit:cover;
}

.place-info{
  padding:20px;
}

.place-info h3{
  margin-bottom:10px;
  color:#0f172a;
}

/* ================= THANK YOU PAGE ================= */

.thankyou-section{
  height:100vh;

  display:flex;
  justify-content:center;
  align-items:center;

  background:
  linear-gradient(
    135deg,
    #2563eb,
    #06b6d4
  );
}

.thankyou-card{
  background:white;

  padding:60px;
  border-radius:25px;

  text-align:center;

  width:90%;
  max-width:550px;

  box-shadow:0 15px 40px rgba(0,0,0,0.2);
}

.success-icon{
  width:90px;
  height:90px;

  background:#22c55e;
  color:white;

  border-radius:50%;

  display:flex;
  justify-content:center;
  align-items:center;

  font-size:45px;
  margin:auto auto 25px;
}

.thankyou-card h1{
  margin-bottom:20px;
  color:#0f172a;
}

.thankyou-card p{
  font-size:18px;
  color:#555;
  margin-bottom:30px;
}

.thankyou-card button{
  padding:16px 40px;

  border:none;
  border-radius:50px;

  background:#2563eb;
  color:white;

  font-size:17px;
  cursor:pointer;
}

.thankyou-card button:hover{
  background:#1d4ed8;
}

/* ================= RESPONSIVE ================= */

@media(max-width:768px){

  .navbar{
    padding:20px;
    flex-direction:column;
  }

  .nav-links{
    margin-top:15px;
  }

  .hero-content h1{
    font-size:42px;
  }

  .booking-hero-text h1{
    font-size:40px;
  }

  .booking-card{
    padding:30px;
  }

}
/* ================= CONTACT SECTION ================= */

.contact-section{
  padding:80px 20px;
  background:#0f172a;
  color:white;
}

.contact-container{
  max-width:1200px;
  margin:auto;
  text-align:center;
}

.contact-container h2{
  font-size:42px;
  margin-bottom:15px;
}

.contact-text{
  font-size:18px;
  color:#cbd5e1;
  margin-bottom:50px;
}

.contact-cards{
  display:flex;
  justify-content:center;
  gap:30px;
  flex-wrap:wrap;
}

.contact-card{
  width:300px;
  background:#1e293b;
  padding:35px 25px;
  border-radius:18px;
  transition:0.4s;
  box-shadow:0 10px 25px rgba(0,0,0,0.2);
}

.contact-card:hover{
  transform:translateY(-10px);
}

.contact-icon{
  font-size:45px;
  margin-bottom:20px;
}

.contact-card h3{
  font-size:26px;
  margin-bottom:15px;
}

.contact-card p{
  color:#cbd5e1;
  font-size:17px;
  line-height:1.6;
}