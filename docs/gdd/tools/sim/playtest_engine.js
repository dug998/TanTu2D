// v10: bản JS của bộ máy thử chơi (v10_playtest.py). Chép từng dòng; parity kiểm bằng node (parity_playtest.js).
function rngMake(seed){let a=seed>>>0;return function(){a=(a+0x6D2B79F5)>>>0;let t=Math.imul(a^(a>>>15),1|a)>>>0;t=(((t+(Math.imul(t^(t>>>7),61|t)>>>0))>>>0)^t)>>>0;return((t^(t>>>14))>>>0)/4294967296}}
function ptRealm(PT,lv){let R=0;PT.R_LV.forEach((v,i)=>{if(lv>=v&&v>0)R=i});return R}
function ptRoll(PT,rnd){const x=rnd()*10000;let acc=0;for(let i=0;i<PT.roll.length;i++){acc+=PT.roll[i];if(x<acc)return i}return PT.roll.length-1}
function ptSim(PT,arch,sect,style,days,seed,over){
  const a=Object.assign({},PT.arch[arch],over||{}),rnd=rngMake(seed);
  let lv=0,prog=0,stock=0,ch=0,chBac=0,daoI=0,dphu=1,fails=0;const kiepLog=[],out=[],ev={},db={phien:0,rut:0,nga:0,lt:0,tanhon:0,cv:0,cay:0};let tl=0,wk=0,wm=1.0,tayTong=0,lv63=0;
  for(let day=1;day<=days;day++){
    const R=ptRealm(PT,lv),team=style=='doi'?1.1:1.0,gqd=(a.afk+a.act*1.3+(lv>=3?1:0))*team,nDb=lv>=PT.db.lv?a.db:0;
    let q=gqd,kt=null;
    while(q>0&&lv<63){const need=PT.lvx[lv+1]-prog;
      if(q>=need){const nxt=lv+1,ri=PT.R_LV.indexOf(nxt);
        if(ri>=2&&kt===null){const incH=PT.income[String(R)],pill=incH*PT.pill_h,prepC=incH*PT.prep_h;
          if(stock<pill){kt='THIEU_DAN';prog=PT.lvx[lv+1];q=0;break}
          stock-=pill;const prep=stock>=prepC;if(prep)stock-=prepC;
          const k=PT.kiep[String(ri)];const p=(prep?k.ps[sect]:k.p0*k.ps[sect]/Math.max(0.01,k.p1))+PT.fail_bonus*Math.min(5,fails);
          if(rnd()<p){kt='QUA';kiepLog.push([day,ri,fails+1,prep?1:0]);fails=0;q-=need;prog=0;lv=nxt}
          else{kt='TRUOT';fails+=1;prog=PT.lvx[lv+1]*0.7;q=0;break}
        }else{if(kt!==null&&ri>=2){prog=PT.lvx[lv+1];q=0;break}q-=need;prog=0;lv=nxt}
      }else{prog+=q;q=0}}
    const R2=ptRealm(PT,lv),incH=PT.income[String(R)],farmH=gqd-nDb*PT.db.gio,inc=incH*farmH;
    let boss=0;if(a.boss&&lv>=23){let best=null;for(const [cap,dong] of PT.boss){if(cap<=lv+9&&(best===null||cap>best[0]))best=[cap,dong]}if(best)boss=a.boss*best[1]*1.4*(style=='boss'?1.3:1.0)}
    let dbv=0;for(let i=0;i<nDb;i++){const v=incH*PT.db.gio*PT.db.giatri;db.phien+=1;db.cay+=incH*PT.db.gio;if(rnd()<PT.db.ext[sect]){db.rut+=1;dbv+=v}else{db.nga+=1;dbv+=v*0.5}if(rnd()<PT.db.kill)db.tanhon+=1;if(rnd()<PT.db.cv)db.cv+=1}
    db.lt+=dbv;const gc=day==1?incH*PT.gc.tan_thu:(day%30==0?incH*PT.gc.thang:0);const income=inc+boss+dbv+gc;stock+=income;if(lv>=63&&!lv63)lv63=day;
    const S={thuoc:0,truyen_tong:0,thue_cho:0,cuong_hoa:0,he_dao:0,gia_toc:0,dong_phu:0,tinh_luyen:0,tay_dp:0};let t;
    t=Math.min(stock,PT.pot[sect][R]*(a.afk+a.act*0.6));S.thuoc=t;stock-=t;
    t=Math.min(stock,400+(PT.tt[String(R)]||0)*a.tran);S.truyen_tong=t;stock-=t;
    t=Math.min(stock,inc*0.005);S.thue_cho=t;stock-=t;
    if(R2>chBac){const target=ch>=1?ch-1:0;ch=target;chBac=R2}
    const extra=arch=='CAY'?2:(stock>2*PT.income[String(R2)]*gqd?1:0),goal=PT.ch_rec[String(R2)]+extra;
    while(ch<goal&&ch<16){const c=PT.E[String(chBac)][ch+1]*9;if(stock>=c){stock-=c;S.cuong_hoa+=c;ch+=1}else break}
    while(daoI<PT.dao.length&&PT.dao[daoI][0]<=lv&&stock>=PT.dao[daoI][1]){stock-=PT.dao[daoI][1];S.he_dao+=PT.dao[daoI][1];daoI+=1}
    t=Math.min(stock,PT.income[String(R)]*a.gop);S.gia_toc=t;stock-=t;
    const dp=PT.dong_phu[String(R2)];if(dp&&dphu<R2-1&&stock>=dp*1.2){stock-=dp;S.dong_phu=dp;dphu+=1}
    const ih2=PT.income[String(R2)],duTru=a.du_tru*ih2*gqd;
    if((day-1)%7==0){wk=0;wm=1.0}
    if(lv>=PT.dp.lv&&ch>=PT.ch_rec[String(R2)]){let ngan=(stock-duTru)*a.tay_f;while(wk<PT.dp.tran_tuan){const c=ih2*PT.dp.gio*wm;if(c<=ngan){stock-=c;ngan-=c;S.tay_dp+=c;wk+=1;wm*=PT.dp.tang;tayTong+=1}else break}}
    if(lv>=PT.tl.lv&&ch>=PT.ch_rec[String(R2)]){while(tl<PT.tl.dong*PT.tl.E.length){const c=ih2*PT.tl.E[Math.floor(tl/PT.tl.dong)];if(stock-c>=duTru){stock-=c;S.tinh_luyen+=c;tl+=1}else break}}
    let evn='';
    for(const e of PT.ev){if(e.d0<=day&&day<=e.d1){evn=e.id;const st=ev[e.id]||(ev[e.id]={xu:0,ngay:0,han3:0,mn:-1,tay:0,mua:'',ngay_dat:0});st.ngay+=1;
      const xd=Math.min(PT.xu.tran,PT.xu.co_ban+PT.xu.moi_gio*a.act);st.xu+=xd;if(PT.xu.moc_3d.includes(st.ngay))st.han3+=3;
      if(st.mn<0&&st.xu>=PT.mask){st.xu-=PT.mask;st.mn=ptRoll(PT,rnd);if(st.mn>=a.muc_mn)st.ngay_dat=st.ngay}
      const total=xd*(e.d1-e.d0+1),budget=total-e.vv-PT.mask;let spent=st.tay*PT.tay;
      while(st.mn>=0&&st.mn<a.muc_mn&&st.xu>=PT.tay&&spent+PT.tay<=budget){st.xu-=PT.tay;st.tay+=1;spent+=PT.tay;const nv=ptRoll(PT,rnd);if(nv>st.mn)st.mn=nv;if(st.mn>=a.muc_mn)st.ngay_dat=st.ngay}
      if(day==e.d1){if(st.xu>=e.vv){st.xu-=e.vv;st.mua='VV'}else if(st.xu>=e.d30){st.xu-=e.d30;st.mua='30D'}else if(st.xu>=e.d7){st.xu-=e.d7;st.mua='7D'}}}}
    const ra=S.thuoc+S.truyen_tong+S.thue_cho+S.cuong_hoa+S.he_dao+S.gia_toc+S.dong_phu+S.tinh_luyen+S.tay_dp;
    out.push({ngay:day,level:lv,canh_gioi:R2,vao:income,ra:ra,ton:stock,cuong_hoa:ch,he_dao:daoI,kiep:kt||'',su_kien:evn,S:S,prog:prog,tinh_luyen:tl,tay:tayTong})}
  return {ngay:out,kiep:kiepLog,su_kien:ev,doat_bao:db,lv63:lv63}}
if(typeof module!=='undefined')module.exports={ptSim,rngMake};
