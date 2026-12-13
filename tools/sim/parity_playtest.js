// So bộ máy thử chơi bản web (JS) với bản tài liệu (Python): cùng dữ liệu, cùng hạt giống → phải ra cùng số.
const fs=require('fs');const {ptSim}=require('./playtest_engine.js');
const dir=process.argv[2];const PT=JSON.parse(fs.readFileSync(dir+'/playtest_data.json','utf8'));const ref=JSON.parse(fs.readFileSync(dir+'/playtest_parity.json','utf8'));
let bad=0;const archs=Object.keys(PT.arch);
for(const r of ref){const ai=archs.indexOf(r.arch),si=PT.sects.indexOf(r.sect);const res=ptSim(PT,r.arch,r.sect,'cay',260,1+ai*10+si);
  const last=res.ngay[res.ngay.length-1],tay=Object.values(res.su_kien).reduce((s,v)=>s+v.tay,0);
  const ok=res.ngay.length==r.so_ngay&&last.level==r.level&&Math.abs(last.ton-r.ton)<1e-3&&last.cuong_hoa==r.cuong_hoa&&res.kiep.length==r.kiep&&tay==r.tay&&last.tinh_luyen==r.tinh_luyen&&last.tay==r.tay_dp&&res.lv63==r.lv63;
  if(!ok){bad++;console.log('LỆCH',r.arch,r.sect,{js:[res.ngay.length,last.level,last.ton,last.cuong_hoa,res.kiep.length,tay],py:[r.so_ngay,r.level,r.ton,r.cuong_hoa,r.kiep,r.tay]})}}
console.log(`Parity thử chơi: ${ref.length-bad}/${ref.length} khớp`);process.exit(bad?1:0);
