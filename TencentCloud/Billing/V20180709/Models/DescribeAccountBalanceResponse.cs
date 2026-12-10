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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class DescribeAccountBalanceResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>接口做过变更,为兼容老接口,本字段与RealBalance相同,为当前真实可用余额,单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Balance")]
        public long? Balance{ get; set; }

        /// <summary>
        /// <p>查询的用户Uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public ulong? Uin{ get; set; }

        /// <summary>
        /// <p>当前真实可用余额,单位 分。RealBalance=CashAccountBalance+IncomeIntoAccountBalance+PresentAccountBalance-FreezeAmount-OweAmount</p><p>单位：分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealBalance")]
        public float? RealBalance{ get; set; }

        /// <summary>
        /// <p>现金账户余额,单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CashAccountBalance")]
        public float? CashAccountBalance{ get; set; }

        /// <summary>
        /// <p>收益转入账户余额,单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncomeIntoAccountBalance")]
        public float? IncomeIntoAccountBalance{ get; set; }

        /// <summary>
        /// <p>赠送账户余额,单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PresentAccountBalance")]
        public float? PresentAccountBalance{ get; set; }

        /// <summary>
        /// <p>冻结金额,单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreezeAmount")]
        public float? FreezeAmount{ get; set; }

        /// <summary>
        /// <p>欠费金额,单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OweAmount")]
        public float? OweAmount{ get; set; }

        /// <summary>
        /// <p>是否允许欠费消费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAllowArrears")]
        [System.Obsolete]
        public bool? IsAllowArrears{ get; set; }

        /// <summary>
        /// <p>是否限制信用额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCreditLimited")]
        [System.Obsolete]
        public bool? IsCreditLimited{ get; set; }

        /// <summary>
        /// <p>信用额度,单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreditAmount")]
        public float? CreditAmount{ get; set; }

        /// <summary>
        /// <p>可用信用额度,单位 分。CreditBalance=CashAccountBalance+IncomeIntoAccountBalance+PresentAccountBalance+CreditAmount-OweAmount</p><p>单位：分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreditBalance")]
        public float? CreditBalance{ get; set; }

        /// <summary>
        /// <p>真实可用信用额度,单位 分。RealCreditBalance=CreditBalance-FreezeAmount</p><p>单位：分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealCreditBalance")]
        public float? RealCreditBalance{ get; set; }

        /// <summary>
        /// <p>临时额度，单位 分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TempCredit")]
        public float? TempCredit{ get; set; }

        /// <summary>
        /// <p>临时额度详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TempAmountInfoList")]
        public UinTempAmountModel[] TempAmountInfoList{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Balance", this.Balance);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "RealBalance", this.RealBalance);
            this.SetParamSimple(map, prefix + "CashAccountBalance", this.CashAccountBalance);
            this.SetParamSimple(map, prefix + "IncomeIntoAccountBalance", this.IncomeIntoAccountBalance);
            this.SetParamSimple(map, prefix + "PresentAccountBalance", this.PresentAccountBalance);
            this.SetParamSimple(map, prefix + "FreezeAmount", this.FreezeAmount);
            this.SetParamSimple(map, prefix + "OweAmount", this.OweAmount);
            this.SetParamSimple(map, prefix + "IsAllowArrears", this.IsAllowArrears);
            this.SetParamSimple(map, prefix + "IsCreditLimited", this.IsCreditLimited);
            this.SetParamSimple(map, prefix + "CreditAmount", this.CreditAmount);
            this.SetParamSimple(map, prefix + "CreditBalance", this.CreditBalance);
            this.SetParamSimple(map, prefix + "RealCreditBalance", this.RealCreditBalance);
            this.SetParamSimple(map, prefix + "TempCredit", this.TempCredit);
            this.SetParamArrayObj(map, prefix + "TempAmountInfoList.", this.TempAmountInfoList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

