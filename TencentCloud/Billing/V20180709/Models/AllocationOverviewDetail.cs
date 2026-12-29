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

    public class AllocationOverviewDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分账单元唯一标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreeNodeUniqKey")]
        public string TreeNodeUniqKey{ get; set; }

        /// <summary>
        /// 分账单元名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreeNodeUniqKeyName")]
        public string TreeNodeUniqKeyName{ get; set; }

        /// <summary>
        /// 日期：结算日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillDate")]
        public string BillDate{ get; set; }

        /// <summary>
        /// 归集费用(现金)：基于归集规则直接归集到分账单元的现金
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatherCashPayAmount")]
        public string GatherCashPayAmount{ get; set; }

        /// <summary>
        /// 归集费用(优惠券)：基于归集规则直接归集到分账单元的资源优惠券
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatherVoucherPayAmount")]
        public string GatherVoucherPayAmount{ get; set; }

        /// <summary>
        /// 归集费用(赠送金)：基于归集规则直接归集到分账单元的资源赠送金
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatherIncentivePayAmount")]
        public string GatherIncentivePayAmount{ get; set; }

        /// <summary>
        /// 归集费用(分成金)：基于归集规则直接归集到分账单元的资源分成金
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatherTransferPayAmount")]
        public string GatherTransferPayAmount{ get; set; }

        /// <summary>
        /// 分摊费用(现金)：基于分摊规则分摊到分账单元的资源现金
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocateCashPayAmount")]
        public string AllocateCashPayAmount{ get; set; }

        /// <summary>
        /// 分摊费用(优惠券)：基于分摊规则分摊到分账单元的资源优惠券
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocateVoucherPayAmount")]
        public string AllocateVoucherPayAmount{ get; set; }

        /// <summary>
        /// 分摊费用(赠送金)：基于分摊规则分摊到分账单元的资源赠送金
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocateIncentivePayAmount")]
        public string AllocateIncentivePayAmount{ get; set; }

        /// <summary>
        /// 分摊费用(分成金)：基于分摊规则分摊到分账单元的资源分成金
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocateTransferPayAmount")]
        public string AllocateTransferPayAmount{ get; set; }

        /// <summary>
        /// <p>现金支付总额，单位为元</p><p>合计费用(现金)：分账单元总费用，归集费用(现金) + 分摊费用(现金)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCashPayAmount")]
        public string TotalCashPayAmount{ get; set; }

        /// <summary>
        /// <p>代金券支付总额，单位为元</p><p>合计费用(优惠券)：分账单元总费用，归集费用(优惠券) + 分摊费用(优惠券)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalVoucherPayAmount")]
        public string TotalVoucherPayAmount{ get; set; }

        /// <summary>
        /// 合计费用(赠送金)：分账单元总费用，归集费用(赠送金) + 分摊费用(赠送金)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalIncentivePayAmount")]
        public string TotalIncentivePayAmount{ get; set; }

        /// <summary>
        /// 合计费用(分成金)：分账单元总费用，归集费用(分成金)+分摊费用(分成金)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTransferPayAmount")]
        public string TotalTransferPayAmount{ get; set; }

        /// <summary>
        /// <p>归集实际成本，单位为元</p><p>归集费用(折后总额)：基于归集规则直接归集到分账单元的资源优惠后总价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatherRealCost")]
        public string GatherRealCost{ get; set; }

        /// <summary>
        /// <p>分摊实际成本，单位为元</p><p>分摊费用(折后总额)：基于分摊规则分摊到分账单元的资源优惠后总价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocateRealCost")]
        public string AllocateRealCost{ get; set; }

        /// <summary>
        /// <p>优惠后总价，单位为元</p><p>合计费用(折后总额)：分账单元总费用，归集费用(折后总额) + 分摊费用(折后总额)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealTotalCost")]
        public string RealTotalCost{ get; set; }

        /// <summary>
        /// 占比(折后总额)：本分账单元合计费用(折后总额)/合计费用(折后总额)*100%
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ratio")]
        public string Ratio{ get; set; }

        /// <summary>
        /// 环比(折后总额)：[本月分账单元合计费用(折后总额) - 上月分账单元合计费用(折后总额)] / 上月分账单元合计费用(折后总额) * 100%
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trend")]
        public string Trend{ get; set; }

        /// <summary>
        /// 环比箭头
        /// upward -上升
        /// downward - 下降
        /// none - 平稳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrendType")]
        public string TrendType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TreeNodeUniqKey", this.TreeNodeUniqKey);
            this.SetParamSimple(map, prefix + "TreeNodeUniqKeyName", this.TreeNodeUniqKeyName);
            this.SetParamSimple(map, prefix + "BillDate", this.BillDate);
            this.SetParamSimple(map, prefix + "GatherCashPayAmount", this.GatherCashPayAmount);
            this.SetParamSimple(map, prefix + "GatherVoucherPayAmount", this.GatherVoucherPayAmount);
            this.SetParamSimple(map, prefix + "GatherIncentivePayAmount", this.GatherIncentivePayAmount);
            this.SetParamSimple(map, prefix + "GatherTransferPayAmount", this.GatherTransferPayAmount);
            this.SetParamSimple(map, prefix + "AllocateCashPayAmount", this.AllocateCashPayAmount);
            this.SetParamSimple(map, prefix + "AllocateVoucherPayAmount", this.AllocateVoucherPayAmount);
            this.SetParamSimple(map, prefix + "AllocateIncentivePayAmount", this.AllocateIncentivePayAmount);
            this.SetParamSimple(map, prefix + "AllocateTransferPayAmount", this.AllocateTransferPayAmount);
            this.SetParamSimple(map, prefix + "TotalCashPayAmount", this.TotalCashPayAmount);
            this.SetParamSimple(map, prefix + "TotalVoucherPayAmount", this.TotalVoucherPayAmount);
            this.SetParamSimple(map, prefix + "TotalIncentivePayAmount", this.TotalIncentivePayAmount);
            this.SetParamSimple(map, prefix + "TotalTransferPayAmount", this.TotalTransferPayAmount);
            this.SetParamSimple(map, prefix + "GatherRealCost", this.GatherRealCost);
            this.SetParamSimple(map, prefix + "AllocateRealCost", this.AllocateRealCost);
            this.SetParamSimple(map, prefix + "RealTotalCost", this.RealTotalCost);
            this.SetParamSimple(map, prefix + "Ratio", this.Ratio);
            this.SetParamSimple(map, prefix + "Trend", this.Trend);
            this.SetParamSimple(map, prefix + "TrendType", this.TrendType);
        }
    }
}

