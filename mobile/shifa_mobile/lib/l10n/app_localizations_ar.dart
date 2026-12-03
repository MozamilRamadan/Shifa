// ignore: unused_import
import 'package:intl/intl.dart' as intl;

import 'app_localizations.dart';

// ignore_for_file: type=lint

/// The translations for Arabic (`ar`).
class AppLocalizationsAr extends AppLocalizations {
  AppLocalizationsAr([String locale = 'ar']) : super(locale);

  @override
  String get appTitle => 'شفاء';

  @override
  String get welcome => 'مرحباً';

  @override
  String get login => 'تسجيل الدخول';

  @override
  String get language => 'اللغة';

  @override
  String get english => 'الإنجليزية';

  @override
  String get arabic => 'العربية';

  @override
  String get selectLanguage => 'اختر اللغة';

  @override
  String get permissions => 'الصلاحيات';

  @override
  String get requestPermission => 'طلب صلاحية الوصول';

  @override
  String get permissionStatus => 'حالة الصلاحية';

  @override
  String get pending => 'قيد الانتظار';

  @override
  String get approved => 'موافق عليها';

  @override
  String get revoked => 'ملغاة';

  @override
  String get noPermissions => 'لا توجد طلبات صلاحيات';

  @override
  String get retry => 'إعادة المحاولة';

  @override
  String get failedToLoadPermissions => 'فشل تحميل الصلاحيات';

  @override
  String get permissionRequests => 'طلبات الصلاحيات';

  @override
  String get rejected => 'مرفوضة';

  @override
  String get doctorId => 'رقم الطبيب';

  @override
  String get createdAt => 'تاريخ الطلب';

  @override
  String get expiresAt => 'تاريخ الانتهاء';
}
