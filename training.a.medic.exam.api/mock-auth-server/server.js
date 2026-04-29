/**
 * Mock AUTH backend on port 5037.
 * POST /auth/login, POST /auth/refresh, POST /auth/logout, GET /api/me, GET /users
 * Run: node server.js
 */
const http = require('http');
const PORT = 5037;

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

const USERS = [
  { id:'aaaaaaaa-0000-0000-0000-000000000001', fullName:'Admin User',     email:'admin@local.dev',      password:'Admin123!', roles:['Admin'],      status:'Active', trainingCenterId:'cccccccc-0000-0000-0000-000000000001' },
  { id:'aaaaaaaa-0000-0000-0000-000000000002', fullName:'Super Admin',    email:'superadmin@local.dev', password:'Admin123!', roles:['SuperAdmin'], status:'Active', trainingCenterId:'cccccccc-0000-0000-0000-000000000001' },
  { id:'eeeeeeee-0000-0000-0000-000000000001', fullName:'Alice Johnson',  email:'alice@example.com',    password:'User123!',  roles:['Student'],    status:'Active', trainingCenterId:'cccccccc-0000-0000-0000-000000000001' },
  { id:'eeeeeeee-0000-0000-0000-000000000002', fullName:'Bob Smith',      email:'bob@example.com',      password:'User123!',  roles:['Student'],    status:'Active', trainingCenterId:'cccccccc-0000-0000-0000-000000000001' },
  { id:'eeeeeeee-0000-0000-0000-000000000003', fullName:'Clara Davis',    email:'clara@example.com',    password:'User123!',  roles:['Student'],    status:'Active', trainingCenterId:'cccccccc-0000-0000-0000-000000000001' },
  { id:'eeeeeeee-0000-0000-0000-000000000004', fullName:'David Martinez', email:'david@example.com',    password:'User123!',  roles:['Student'],    status:'Active', trainingCenterId:'cccccccc-0000-0000-0000-000000000001' },
];

function b64url(obj){ return Buffer.from(JSON.stringify(obj)).toString('base64').replace(/\+/g,'-').replace(/\//g,'_').replace(/=/g,''); }
function makeJwt(u){ const now=Math.floor(Date.now()/1000); return `${b64url({alg:'HS256',typ:'JWT'})}.${b64url({sub:u.id,email:u.email,[ROLE_CLAIM]:u.roles.length===1?u.roles[0]:u.roles,trainingCenterId:u.trainingCenterId,iat:now,exp:now+3600})}.${b64url({mock:true})}`; }

const sessions=new Map();
function makeRefresh(uid){ const t=`r_${uid}_${Date.now()}`; sessions.set(t,uid); return t; }
function resolveRefresh(t){ const uid=sessions.get(t); return USERS.find(u=>u.id===uid)??null; }

function getBody(req){ return new Promise(ok=>{ let d=''; req.on('data',c=>d+=c); req.on('end',()=>{ try{ok(JSON.parse(d||'{}'))}catch{ok({})} }); }); }
function parseCookies(req){ return Object.fromEntries((req.headers['cookie']??'').split(';').map(c=>{ const[k,...v]=c.trim().split('='); return[k,v.join('=')] })); }
function json(req,res,status,body,extra={}){ res.writeHead(status,{'Content-Type':'application/json','Access-Control-Allow-Origin':req.headers['origin']??'*','Access-Control-Allow-Credentials':'true','Access-Control-Allow-Headers':'Content-Type,Authorization','Access-Control-Allow-Methods':'GET,POST,PUT,PATCH,DELETE,OPTIONS',...extra}); res.end(JSON.stringify(body)); }

http.createServer(async(req,res)=>{
  const url=new URL(req.url,`http://localhost:${PORT}`),path=url.pathname,method=req.method.toUpperCase();
  console.log(`${method} ${path}`);
  if(method==='OPTIONS'){json(req,res,204,{});return;}

  if(method==='POST'&&path==='/auth/login'){
    const b=await getBody(req),u=USERS.find(u=>u.email===b.email&&u.password===b.password);
    if(!u){json(req,res,401,{message:'Invalid email or password.'});return;}
    json(req,res,200,{accessToken:makeJwt(u),userId:u.id,email:u.email,roles:u.roles},{'Set-Cookie':`refreshToken=${makeRefresh(u.id)}; HttpOnly; Path=/; SameSite=Lax; Max-Age=86400`});
    return;
  }
  if(method==='POST'&&path==='/auth/refresh'){
    const u=resolveRefresh(parseCookies(req).refreshToken??'');
    if(!u){json(req,res,401,{message:'No refresh token.'});return;}
    json(req,res,200,{accessToken:makeJwt(u)});return;
  }
  if(method==='POST'&&path==='/auth/logout'){
    sessions.delete(parseCookies(req).refreshToken??'');
    json(req,res,200,{ok:true},{'Set-Cookie':'refreshToken=; HttpOnly; Path=/; Max-Age=0'});return;
  }
  if(method==='GET'&&path==='/api/me'){
    const auth=req.headers['authorization']??'',token=auth.startsWith('Bearer ')?auth.slice(7):'';
    if(!token){json(req,res,401,{message:'Unauthorized'});return;}
    try{const p=JSON.parse(Buffer.from(token.split('.')[1],'base64').toString());json(req,res,200,{userId:p.sub,email:p.email,roles:Array.isArray(p[ROLE_CLAIM])?p[ROLE_CLAIM]:[p[ROLE_CLAIM]]});}
    catch{json(req,res,401,{message:'Bad token'});}
    return;
  }
  if(method==='GET'&&path==='/users'){
    const role=url.searchParams.get('role'),search=(url.searchParams.get('search')??'').toLowerCase();
    const page=parseInt(url.searchParams.get('page')??'1',10),pageSize=parseInt(url.searchParams.get('pageSize')??'20',10);
    let f=USERS;
    if(role) f=f.filter(u=>u.roles.includes(role));
    if(search) f=f.filter(u=>u.fullName.toLowerCase().includes(search)||u.email.toLowerCase().includes(search));
    json(req,res,200,{items:f.slice((page-1)*pageSize,page*pageSize).map(({id,fullName,email,roles,status})=>({id,fullName,email,roles,status})),page,pageSize,totalCount:f.length});
    return;
  }
  json(req,res,404,{message:`Not found: ${method} ${path}`});
}).listen(PORT,()=>{
  console.log(`Mock AUTH server on http://localhost:${PORT}`);
  console.log('  admin@local.dev / Admin123! (Admin)');
  console.log('  superadmin@local.dev / Admin123! (SuperAdmin)');
});
