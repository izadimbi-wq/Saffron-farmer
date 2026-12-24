import 'package:flutter_test/flutter_test.dart';
import 'package:saffron_farmer/main.dart';

void main() {
  testWidgets('shows the Radkan farm title', (tester) async {
    await tester.pumpWidget(const SaffronFarmerApp());
    expect(find.textContaining('کشاورز زعفران‌کار'), findsOneWidget);
    expect(find.text('نمای مزرعه'), findsOneWidget);
    expect(find.text('داخل اتاقک'), findsOneWidget);
  });
}
