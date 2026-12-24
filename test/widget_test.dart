import 'package:flutter_test/flutter_test.dart';
import 'package:saffron_farmer/main.dart';

void main() {
  testWidgets('shows the Radkan farm prototype and navigation', (tester) async {
    await tester.pumpWidget(const SaffronFarmerApp());
    expect(find.text('کشاورز زعفران‌کار'), findsOneWidget);
    expect(find.text('مزرعه'), findsOneWidget);
    expect(find.text('اتاقک'), findsOneWidget);
    expect(find.text('اطلاعات'), findsOneWidget);
  });
}
