
    const steps = document.querySelectorAll('.step');
    let currentStep = 0;

    function showStep(index) {
        steps.forEach((step, i) => {
            step.style.display = i === index ? 'block' : 'none';
        });
    }

    function isStepCompletelyFilled(stepIndex) {
        const inputs = steps[stepIndex].querySelectorAll('input, select');
    for (const input of inputs) {
            const type = input.type;
    const value = input.value?.trim();

    if (type === "file") {
                if (!input.files || input.files.length === 0) return false;
            } else if (type === "select-one") {
                if (value === "") return false;
            } else {
                if (!value || value.length === 0) return false;
            }
        }
    return true;
    }

    function goNext() {
        if (isStepCompletelyFilled(currentStep)) {
            if (currentStep < steps.length - 1) {
        currentStep++;
    showStep(currentStep);
            }
        } else {
        alert("يرجى تعبئة جميع الحقول قبل الانتقال.");
        }
    }

    function goBack() {
        if (currentStep > 0) {
        currentStep--;
    showStep(currentStep);
        }
    }

    function showPrivacyPolicy() {
        document.getElementById('privacyModal').style.display = 'flex';
    }

    function closePrivacyPolicy() {
        document.getElementById('privacyModal').style.display = 'none';
    }


    // منع الإرسال إذا لم يتم تعبئة كل الخطوات
    document.getElementById('registerForm').addEventListener('submit', function (e) {
         for (let i = 0; i < steps.length; i++) {
             if (!isStepCompletelyFilled(i)) {
        e.preventDefault();
    alert("يرجى تعبئة جميع الحقول.");
    showStep(i);
    currentStep = i;
    return;
             }
         }

    if (!document.getElementById('privacyCheck').checked) {
        e.preventDefault();
    alert("يجب الموافقة على سياسة الخصوصية قبل التسجيل.");
    showStep(3); // الخطوة الأخيرة
    currentStep = 4;
         }
     });

    // عرض أول خطوة عند التحميل
    showStep(currentStep);



