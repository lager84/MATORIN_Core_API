using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_Insert_Tinkoff_Pay
    {
        [Key]
        public string ID { get; set; }
    }

    public class Params_Insert_Tinkoff_Pay
    {
            public string  success {get; set;} //True или False
            public string  errorCode {get; set;} //Код ошибки
            public string  terminalKey {get; set;} // Номер терминала
            public string  status {get; set;}  // Статус
            public string  paymentId {get; set;} // Из платежа
            public string  orderId {get; set;} // Из платежа
            public string  amount {get; set;} // Сумма в копейках
            public string  paymentURL {get; set;} //ApplePay или Card
            public string  tokenID {get; set;} // Гуид ЛС
            public string  f_amount {get; set; } // Сумма обычная начальная
            public string  e_amount {get; set; }  // Сумма обычная конечная скорее всего одинаковая  но если меняется
            public string  req_id {get; set;} // Пустое
            public string  obj {get; set;} // Адрес
            public string  login {get; set;} // Лицевой счет
            public string  msg {get; set;} // Если ошибка сообщение
            public string  details {get; set; }// Если ошибка сообщение детали
            public string  shop_id {get; set;} // Код магазина Тинькоф
            public string  pay_guid { get; set; } //Из Get_accural_payments

    }

    public class Rootobject_Insert_Tinkoff_Pay
    {
        public Resultdata_Insert_Tinkoff_Pay ResultData { get; set; }
    }

    public class Resultdata_Insert_Tinkoff_Pay
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public string ID { get; set; }
        public string COUNT { get; set; }
    }
}