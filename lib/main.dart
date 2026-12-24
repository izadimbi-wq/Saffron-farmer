import 'package:flutter/material.dart';

void main() => runApp(const SaffronFarmerApp());

class SaffronFarmerApp extends StatelessWidget {
  const SaffronFarmerApp({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
    debugShowCheckedModeBanner: false,
    title: 'کشاورز زعفران‌کار',
    theme: ThemeData(useMaterial3: true, colorScheme: ColorScheme.fromSeed(seedColor: const Color(0xFF657A3D))),
    home: const FarmHomePage(),
  );
}

class FarmHomePage extends StatefulWidget {
  const FarmHomePage({super.key});
  @override
  State<FarmHomePage> createState() => _FarmHomePageState();
}

class _FarmHomePageState extends State<FarmHomePage> {
  bool interior = false, waterToPond = true, gateOpen = false;
  Offset farmerPosition = const Offset(205, 355);
  String actionMessage = 'کشاورز آماده کار در مزرعه است';

  void moveFarmer(double dx, double dy) {
    setState(() {
      farmerPosition = Offset(
        (farmerPosition.dx + dx).clamp(20.0, 365.0).toDouble(),
        (farmerPosition.dy + dy).clamp(165.0, 510.0).toDouble(),
      );
      actionMessage = 'کشاورز در حال حرکت در مزرعه است';
    });
  }
  @override
  Widget build(BuildContext context) => Directionality(
    textDirection: TextDirection.rtl,
    child: Scaffold(
      backgroundColor: const Color(0xFFE9E3D2),
      appBar: AppBar(title: const Text('کشاورز زعفران‌کار | رادکان'), backgroundColor: const Color(0xFF52683A), foregroundColor: Colors.white),
      body: SafeArea(child: Column(children: [
        Padding(padding: const EdgeInsets.all(12), child: Row(children: [
          Expanded(child: _mode('نمای مزرعه', !interior, () => setState(() => interior = false))),
          const SizedBox(width: 8),
          Expanded(child: _mode('داخل اتاقک', interior, () => setState(() => interior = true))),
        ])),
        Expanded(child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 12),
          child: ClipRRect(borderRadius: BorderRadius.circular(20), child: CustomPaint(
            painter: interior ? InteriorPainter() : FarmPainter(waterToPond: waterToPond, gateOpen: gateOpen, farmerPosition: farmerPosition),
            child: const SizedBox.expand(),
          )),
        )),
        if (!interior) Padding(padding: const EdgeInsets.all(12), child: Column(children: [
          Row(children: [
            Expanded(child: FilledButton.tonalIcon(onPressed: () => setState(() => waterToPond = !waterToPond), icon: const Icon(Icons.water), label: Text(waterToPond ? 'آب به استخر' : 'آب به زمین'))),
            const SizedBox(width: 8),
            Expanded(child: FilledButton.tonalIcon(onPressed: () => setState(() => gateOpen = !gateOpen), icon: Icon(gateOpen ? Icons.lock_open : Icons.lock), label: Text(gateOpen ? 'بستن در ورودی' : 'باز کردن در ورودی'))),
          ]),
          const SizedBox(height: 5),
          const Text('حقابه رودخانه رادکان: هر ۹ روز، به مدت ۲ ساعت', style: TextStyle(fontWeight: FontWeight.w600)),
          const SizedBox(height: 8),
          Row(mainAxisAlignment: MainAxisAlignment.center, children: [
            _moveButton(Icons.keyboard_arrow_right, () => moveFarmer(18, 0)),
            _moveButton(Icons.keyboard_arrow_up, () => moveFarmer(0, -18)),
            _moveButton(Icons.keyboard_arrow_down, () => moveFarmer(0, 18)),
            _moveButton(Icons.keyboard_arrow_left, () => moveFarmer(-18, 0)),
            const SizedBox(width: 8),
            FilledButton(onPressed: () => setState(() => actionMessage = 'کشاورز: آماده کاشت و رسیدگی به زمین'), child: const Text('تعامل')),
          ]),
          Text(actionMessage, style: const TextStyle(fontSize: 12)),
        ])) else const Padding(padding: EdgeInsets.all(14), child: Text('اتاق اصلی ۴ × ۷ متر | دیوارهای کاهگلی')),
      ])),
    ),
  );

  Widget _moveButton(IconData icon, VoidCallback tap) => Padding(
    padding: const EdgeInsets.symmetric(horizontal: 2),
    child: IconButton.filledTonal(onPressed: tap, icon: Icon(icon), tooltip: 'حرکت کشاورز'),
  );

  Widget _mode(String label, bool selected, VoidCallback tap) => FilledButton(
    onPressed: tap,
    style: FilledButton.styleFrom(backgroundColor: selected ? const Color(0xFF52683A) : const Color(0xFFD1C8B2), foregroundColor: selected ? Colors.white : const Color(0xFF34412A), padding: const EdgeInsets.symmetric(vertical: 13)),
    child: Text(label),
  );
}

class FarmPainter extends CustomPainter {
  final bool waterToPond, gateOpen;
  final Offset farmerPosition;
  FarmPainter({required this.waterToPond, required this.gateOpen, required this.farmerPosition});
  void label(Canvas c, String s, Offset o, double z, Color color) {
    final t = TextPainter(text: TextSpan(text: s, style: TextStyle(color: color, fontSize: z, fontWeight: FontWeight.bold)), textDirection: TextDirection.rtl)..layout();
    t.paint(c, o);
  }
  @override
  void paint(Canvas c, Size size) {
    c.save(); c.scale(size.width/390, size.height/560);
    final p = Paint();
    p.color = const Color(0xFFB7A47B); c.drawRect(const Rect.fromLTWH(0,0,390,560),p);
    p.color = const Color(0xFF9B8A65); c.drawPath(Path()..moveTo(0,105)..lineTo(390,65)..lineTo(390,112)..lineTo(0,155)..close(),p);
    p.color = const Color(0xFF87965A); c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(18,175,125,135),const Radius.circular(8)),p);
    p.color = const Color(0xFF74874D); c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(18,325,125,190),const Radius.circular(8)),p);
    for(int i=0;i<7;i++){c.drawLine(Offset(28+i*17.0,185),Offset(28+i*17.0,300),Paint()..color=const Color(0xFFD0BD8A)..strokeWidth=2);}
    p.color = const Color(0xFF6C9A9A);
    c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(145,126,220,13),const Radius.circular(6)),p);
    c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(260,126,12,120),const Radius.circular(5)),p);
    if(waterToPond){c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(260,225,12,105),const Radius.circular(5)),p);}else{c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(145,126,12,240),const Radius.circular(5)),p);}
    p.color=const Color(0xFF6E7770); c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(175,270,190,205),const Radius.circular(9)),p);
    p.color=const Color(0xFF4E91A2); c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(183,278,174,189),const Radius.circular(6)),p);
    for(int i=0;i<5;i++){c.drawLine(Offset(195,300+i*31.0),Offset(345,300+i*31.0),Paint()..color=const Color(0xFF9BCBD0)..strokeWidth=1.2);}
    final fence=Paint()..color=const Color(0xFF514A3B)..strokeWidth=3..style=PaintingStyle.stroke;
    c.drawRect(const Rect.fromLTWH(168,263,204,220),fence);
    for(int x=175;x<=365;x+=18){c.drawLine(Offset(x.toDouble(),263),Offset(x.toDouble(),248),fence);c.drawLine(Offset(x.toDouble(),483),Offset(x.toDouble(),495),fence);}
    c.drawLine(const Offset(265,483),Offset(gateOpen?235:295,483),Paint()..color=const Color(0xFF514A3B)..strokeWidth=5);
    p.color=const Color(0xFF514B43); c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(22,385,125,100),const Radius.circular(5)),p);
    p.color=const Color(0xFF74685A); c.drawRect(const Rect.fromLTWH(18,375,133,16),p);
    p.color=const Color(0xFFB9D5D4); c.drawRect(const Rect.fromLTWH(73,405,48,35),p);
    p.color=const Color(0xFF3D3329); c.drawRect(const Rect.fromLTWH(28,418,19,58),p);
    p.color=const Color(0xFFD4B16A); c.drawCircle(const Offset(42,447),3,p);
    // کشاورز: سر، بدن و پاها
    final person = Paint()..style = PaintingStyle.fill;
    person.color = const Color(0xFF3B3025);
    c.drawCircle(farmerPosition.translate(0, -13), 7, person);
    person.color = const Color(0xFFB65D35);
    c.drawRRect(RRect.fromRectAndRadius(Rect.fromCenter(center: farmerPosition, width: 15, height: 22), const Radius.circular(4)), person);
    final legs = Paint()..color = const Color(0xFF3B3025)..strokeWidth = 3..strokeCap = StrokeCap.round;
    c.drawLine(farmerPosition.translate(-4, 10), farmerPosition.translate(-7, 18), legs);
    c.drawLine(farmerPosition.translate(4, 10), farmerPosition.translate(7, 18), legs);
    label(c,'اتاقک کارگری',const Offset(24,490),12,Colors.white);
    label(c,'استخر ذخیره آب',const Offset(220,485),13,const Color(0xFF263D3F));
    label(c,'کانال آب',const Offset(295,116),11,Colors.white);
    label(c,'زمین کشاورزی',const Offset(25,330),12,Colors.white);
    label(c,'جاده خاکی',const Offset(22,85),12,Colors.white);
    label(c,'انشعاب آب',const Offset(276,205),10,const Color(0xFF243D3E));
    c.restore();
  }
  @override
  bool shouldRepaint(covariant FarmPainter old) => old.waterToPond!=waterToPond || old.gateOpen!=gateOpen || old.farmerPosition!=farmerPosition;
}

class InteriorPainter extends CustomPainter {
  void label(Canvas c,String s,Offset o,double z,Color color){
    final t=TextPainter(text:TextSpan(text:s,style:TextStyle(color:color,fontSize:z,fontWeight:FontWeight.bold)),textDirection:TextDirection.rtl)..layout();t.paint(c,o);
  }
  @override
  void paint(Canvas c,Size size){
    c.save();c.scale(size.width/390,size.height/560);final p=Paint();
    p.color=const Color(0xFFB99A67);c.drawRect(const Rect.fromLTWH(0,0,390,560),p);
    p.color=const Color(0xFF9A7145);c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(25,30,340,500),const Radius.circular(8)),p);
    p.color=const Color(0xFFC8A879);c.drawRect(const Rect.fromLTWH(38,42,314,476),p);
    p.color=const Color(0xFF477D89);c.drawRect(const Rect.fromLTWH(120,55,150,24),p);
    p.color=const Color(0xFFA9D4D5);c.drawRect(const Rect.fromLTWH(124,58,142,18),p);
    label(c,'پنجره رو به استخر',const Offset(139,86),11,const Color(0xFF47351F));
    p.color=const Color(0xFF755038);c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(260,165,65,205),const Radius.circular(5)),p);
    p.color=const Color(0xFFB88B58);c.drawRect(const Rect.fromLTWH(252,158,80,18),p);
    p.color=const Color(0xFF9CB7B5);c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(267,165,49,32),const Radius.circular(6)),p);
    p.color=const Color(0xFF596D6B);c.drawCircle(const Offset(291,180),5,p);
    label(c,'کابینت و سینک',const Offset(253,378),11,const Color(0xFF49341F));
    p.color=const Color(0xFF55463A);c.drawRRect(RRect.fromRectAndRadius(const Rect.fromLTWH(260,420,65,65),const Radius.circular(5)),p);
    p.color=const Color(0xFF29231F);c.drawRect(const Rect.fromLTWH(276,433,32,36),p);
    p.color=const Color(0xFFE28C36);c.drawCircle(const Offset(292,455),9,p);
    p.color=const Color(0xFF51463A);c.drawRect(const Rect.fromLTWH(285,390,15,30),p);
    label(c,'اجاق هیزمی',const Offset(259,490),11,const Color(0xFF49341F));
    p.color=const Color(0xFF60432F);c.drawRect(const Rect.fromLTWH(55,435,45,70),p);
    p.color=const Color(0xFFD7B66F);c.drawCircle(const Offset(91,470),3,p);
    final texture=Paint()..color=const Color(0xFF9D784E)..strokeWidth=1.4;
    for(int i=0;i<70;i++){final x=55.0+((i*47)%280);final y=105.0+((i*71)%390);c.drawLine(Offset(x,y),Offset(x+4,y+1),texture);}
    label(c,'فضای سنتی کاهگلی',const Offset(65,18),13,const Color(0xFF49341F));c.restore();
  }
  @override
  bool shouldRepaint(covariant CustomPainter oldDelegate)=>false;
}
