/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Essbasic.V20201222.Models
{
    using System.Collections.Generic;

    public class CheckBankCard4EVerificationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 调用方信息; 必选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Caller")]
        public Caller Caller{ get; set; }

        /// <summary>
        /// 银行卡号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BankCard")]
        public string BankCard{ get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 身份证件号码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardNumber")]
        public string IdCardNumber{ get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mobile")]
        public string Mobile{ get; set; }

        /// <summary>
        /// 身份证件类型; ID_CARD
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardType")]
        public string IdCardType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Caller.", this.Caller);
            this.SetParamSimple(map, prefix + "BankCard", this.BankCard);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "IdCardNumber", this.IdCardNumber);
            this.SetParamSimple(map, prefix + "Mobile", this.Mobile);
            this.SetParamSimple(map, prefix + "IdCardType", this.IdCardType);
        }
    }
}

