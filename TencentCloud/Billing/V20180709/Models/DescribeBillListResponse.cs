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

    public class DescribeBillListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 收支明细列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransactionList")]
        public BillTransactionInfo[] TransactionList{ get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 退费总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnAmount")]
        public float? ReturnAmount{ get; set; }

        /// <summary>
        /// 充值总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RechargeAmount")]
        public float? RechargeAmount{ get; set; }

        /// <summary>
        /// 冻结总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockAmount")]
        public float? BlockAmount{ get; set; }

        /// <summary>
        /// 解冻总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnblockAmount")]
        public float? UnblockAmount{ get; set; }

        /// <summary>
        /// 扣费总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductAmount")]
        public float? DeductAmount{ get; set; }

        /// <summary>
        /// 资金转入总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentInAmount")]
        public float? AgentInAmount{ get; set; }

        /// <summary>
        /// 垫付充值总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceRechargeAmount")]
        public float? AdvanceRechargeAmount{ get; set; }

        /// <summary>
        /// 提现扣减总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithdrawAmount")]
        public float? WithdrawAmount{ get; set; }

        /// <summary>
        /// 资金转出总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentOutAmount")]
        public float? AgentOutAmount{ get; set; }

        /// <summary>
        /// 还垫付总额，单位（分）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancePayAmount")]
        public float? AdvancePayAmount{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "TransactionList.", this.TransactionList);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "ReturnAmount", this.ReturnAmount);
            this.SetParamSimple(map, prefix + "RechargeAmount", this.RechargeAmount);
            this.SetParamSimple(map, prefix + "BlockAmount", this.BlockAmount);
            this.SetParamSimple(map, prefix + "UnblockAmount", this.UnblockAmount);
            this.SetParamSimple(map, prefix + "DeductAmount", this.DeductAmount);
            this.SetParamSimple(map, prefix + "AgentInAmount", this.AgentInAmount);
            this.SetParamSimple(map, prefix + "AdvanceRechargeAmount", this.AdvanceRechargeAmount);
            this.SetParamSimple(map, prefix + "WithdrawAmount", this.WithdrawAmount);
            this.SetParamSimple(map, prefix + "AgentOutAmount", this.AgentOutAmount);
            this.SetParamSimple(map, prefix + "AdvancePayAmount", this.AdvancePayAmount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

