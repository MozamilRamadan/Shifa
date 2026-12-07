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

  @override
  String get approve => 'موافقة';

  @override
  String get reject => 'رفض';

  @override
  String get permissionApproved => 'تمت الموافقة على الصلاحية بنجاح';

  @override
  String get permissionRejected => 'تم رفض الصلاحية بنجاح';

  @override
  String get revoke => 'سحب الصلاحية';

  @override
  String get myPatients => 'مرضاي';

  @override
  String get failedToLoadPatients => 'فشل تحميل المرضى';

  @override
  String get noApprovedPatients => 'لا يوجد مرضى معتمدون حتى الآن';

  @override
  String get previous => 'السابق';

  @override
  String get next => 'التالي';

  @override
  String get medicalRecords => 'السجلات الطبية';

  @override
  String get failedToLoadRecords => 'فشل تحميل السجلات الطبية';

  @override
  String get noMedicalRecords => 'لا توجد سجلات طبية';

  @override
  String get diagnosis => 'التشخيص';

  @override
  String get doctor => 'الطبيب';

  @override
  String get recordDate => 'التاريخ';

  @override
  String get description => 'الوصف';

  @override
  String get treatment => 'العلاج';

  @override
  String get prescription => 'الوصفة الطبية';

  @override
  String get attachments => 'المرفقات';

  @override
  String get createMedicalRecord => 'إنشاء سجل طبي';

  @override
  String get recordTitle => 'العنوان';

  @override
  String get createRecord => 'إنشاء السجل';

  @override
  String get titleRequired => 'العنوان مطلوب';

  @override
  String get diagnosisRequired => 'التشخيص مطلوب';

  @override
  String get recordCreatedSuccessfully => 'تم إنشاء السجل الطبي بنجاح';

  @override
  String get failedToCreateRecord => 'فشل إنشاء السجل الطبي';

  @override
  String get myAppointments => 'مواعيدي';

  @override
  String get failedToLoadAppointments => 'فشل تحميل المواعيد';

  @override
  String get noAppointments => 'لا توجد مواعيد';

  @override
  String get confirmed => 'مؤكد';

  @override
  String get completed => 'مكتمل';

  @override
  String get cancelled => 'ملغي';

  @override
  String get noShow => 'لم يحضر';

  @override
  String get cancelAppointmentTitle => 'إلغاء الموعد؟';

  @override
  String get cancelAppointmentMessage =>
      'هل أنت متأكد أنك تريد إلغاء هذا الموعد؟';

  @override
  String get no => 'لا';

  @override
  String get yesCancel => 'نعم، ألغِ الموعد';

  @override
  String get completeAppointmentTitle => 'إنهاء الموعد؟';

  @override
  String get completeAppointmentMessage =>
      'هل أنت متأكد من تسجيل الموعد كمكتمل؟';

  @override
  String get noShowTitle => 'تسجيل عدم الحضور؟';

  @override
  String get noShowMessage => 'هل أنت متأكد أن المريض لم يحضر؟';

  @override
  String get yesComplete => 'نعم، أنهِ الموعد';

  @override
  String get yesNoShow => 'نعم، سجّل عدم الحضور';

  @override
  String get profile => 'ملفي الشخصي';

  @override
  String get firstName => 'الاسم الأول';

  @override
  String get lastName => 'اسم العائلة';

  @override
  String get firstNameRequired => 'الاسم الأول مطلوب';

  @override
  String get lastNameRequired => 'اسم العائلة مطلوب';

  @override
  String get saveChanges => 'حفظ التغييرات';

  @override
  String get profileUpdated => 'تم تحديث الملف الشخصي بنجاح';

  @override
  String get failedToLoadProfile => 'فشل تحميل الملف الشخصي';

  @override
  String get failedToUpdateProfile => 'فشل تحديث الملف الشخصي';

  @override
  String get doctorPermissionsTitle => 'طلب الوصول إلى بيانات المريض';

  @override
  String get patientId => 'رقم المريض';

  @override
  String get enterPatientId => 'أدخل رقم المريض';

  @override
  String get patientIdRequired => 'رقم المريض مطلوب';

  @override
  String get validPatientId => 'أدخل رقم مريض صحيح';

  @override
  String get reasonOptional => 'السبب (اختياري)';

  @override
  String get sendRequest => 'إرسال الطلب';

  @override
  String get permissionRequestSent => 'تم إرسال طلب الصلاحية بنجاح';

  @override
  String failedToSendPermissionRequest(String error) {
    return 'فشل إرسال الطلب: $error';
  }

  @override
  String get permissionReason => 'سبب طلب الصلاحية';

  @override
  String get noReasonProvided => 'لم يحدد الطبيب سبباً للطلب';

  @override
  String get patientIdLabel => 'رقم المريض';

  @override
  String get changePassword => 'تغيير كلمة المرور';

  @override
  String get logout => 'تسجيل الخروج';

  @override
  String get becomeDoctor => 'التحول إلى طبيب';

  @override
  String get becomeDoctorSubtitle =>
      'قدّم طلباً للحصول على حساب طبيب واعتماد مؤهلاتك.';

  @override
  String get doctorApplication => 'طلب الانضمام كطبيب';

  @override
  String get doctorApplicationDescription =>
      'أكمل البيانات التالية للتقديم كطبيب. سيقوم مسؤول النظام بمراجعة طلبك.';

  @override
  String get specialization => 'التخصص';

  @override
  String get specializationHint => 'مثال: أمراض القلب';

  @override
  String get specializationRequired => 'التخصص مطلوب';

  @override
  String get licenseNumber => 'رقم الترخيص الطبي';

  @override
  String get licenseNumberHint => 'أدخل رقم الترخيص الطبي';

  @override
  String get licenseNumberRequired => 'رقم الترخيص مطلوب';

  @override
  String get qualification => 'المؤهل العلمي';

  @override
  String get qualificationHint => 'مثال: بكالوريوس الطب والجراحة';

  @override
  String get yearsOfExperience => 'سنوات الخبرة';

  @override
  String get yearsOfExperienceHint => 'مثال: 5';

  @override
  String get invalidExperience => 'أدخل رقماً بين 0 و70';

  @override
  String get clinicAddress => 'عنوان العيادة';

  @override
  String get clinicAddressHint => 'أدخل عنوان العيادة (اختياري)';

  @override
  String get submitApplication => 'إرسال الطلب';

  @override
  String get applicationNote =>
      'سيظل حسابك حساب مريض حتى يوافق مسؤول النظام على طلبك.';

  @override
  String get applicationSubmitted => 'تم إرسال الطلب!';

  @override
  String get applicationSubmittedMessage =>
      'تم إرسال طلبك بنجاح. سيقوم مسؤول النظام بمراجعة بياناتك، وستحصل على صلاحيات الطبيب بعد الموافقة.';

  @override
  String get backToProfile => 'العودة إلى الملف الشخصي';

  @override
  String get applicationFailed => 'فشل إرسال الطلب. يرجى المحاولة مرة أخرى.';

  @override
  String get applicationAlreadyExists => 'يوجد ملف طبيب أو طلب سابق بالفعل.';

  @override
  String get applicationInvalidData =>
      'يرجى مراجعة البيانات والمحاولة مرة أخرى.';

  @override
  String get applicationUnauthorized => 'ليس لديك صلاحية لتقديم هذا الطلب.';

  @override
  String get requiredField => 'هذا الحقل مطلوب';

  @override
  String get minimumTwoCharacters => 'يجب إدخال حرفين على الأقل';

  @override
  String get minimumThreeCharacters => 'يجب إدخال 3 أحرف على الأقل';

  @override
  String get doctorApplicationStatus => 'حالة طلب الطبيب';

  @override
  String get doctorApplicationPending => 'قيد المراجعة';

  @override
  String get doctorApplicationPendingDescription =>
      'طلبك قيد المراجعة من مسؤول النظام. يرجى الانتظار حتى انتهاء المراجعة.';

  @override
  String get doctorApplicationApproved => 'تمت الموافقة على الطلب';

  @override
  String get doctorApplicationApprovedDescription =>
      'تهانينا! تمت الموافقة على طلب انضمامك كطبيب.';

  @override
  String get doctorApplicationRejected => 'تم رفض الطلب';

  @override
  String get doctorApplicationRejectedDescription =>
      'للأسف، تم رفض طلبك. يرجى التواصل مع مسؤول النظام لمعرفة المزيد.';

  @override
  String get doctorApplicationUnknown => 'حالة غير معروفة';

  @override
  String get doctorApplicationUnknownDescription => 'تعذر تحديد حالة طلبك.';

  @override
  String get doctorApplicationDetails => 'تفاصيل الطلب';

  @override
  String get refreshApplicationStatus => 'تحديث الحالة';

  @override
  String get applicationStatusLoadFailed =>
      'تعذر تحميل حالة طلب الطبيب. يرجى المحاولة مرة أخرى.';
}
