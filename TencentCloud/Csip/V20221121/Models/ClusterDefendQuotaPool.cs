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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ClusterDefendQuotaPool : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否存在有效订单。true 表示存在有效订单（含正常、隔离、试用中），false 表示无有效订单，此时其余数值字段为 0、SharedAppList 为空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasOrder")]
        public bool? HasOrder{ get; set; }

        /// <summary>
        /// 额度是否来自试用订单。true 表示试用中，此类额度不可共享、不可直接扩容，到期后额度失效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTrial")]
        public bool? IsTrial{ get; set; }

        /// <summary>
        /// 额度池订单是否已开启弹性扩容，与计费方式无关。主机池取订单的自动扩容总开关（预付费自动加购与后付费弹性两种模式都为已开启），容器池取容器弹性扩容开关。true 表示订单已开启弹性扩容，false 表示未开启，无有效订单时也为 false。该字段仅回显订单开关，超额部分是否可继续使用及是否按量计费，还取决于订单状态、到期时间与后付费资源开通情况，由开启防护的额度校验与计费链路判定。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElasticEnabled")]
        public bool? ElasticEnabled{ get; set; }

        /// <summary>
        /// 订单账号 AppID。无有效订单时为 0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppID")]
        public long? OwnerAppID{ get; set; }

        /// <summary>
        /// 订单账号 UIN。无有效订单时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// 订单账号昵称。无有效订单时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerNickName")]
        public string OwnerNickName{ get; set; }

        /// <summary>
        /// 是否可直接扩容。true 表示当前登录账号为订单账号且订单非试用订单；false 表示需前往订单账号扩容或试用订单需先购买转正。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanExpand")]
        public bool? CanExpand{ get; set; }

        /// <summary>
        /// 购买量。主机旗舰版授权单位为个，容器防护核数单位为核。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 用量，为订单账号与全部共享账号的合计。主机旗舰版授权为已绑定授权数，单位为个；容器防护核数为已开启防护集群的计费核数之和（向上取整），单位为核。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Used")]
        public long? Used{ get; set; }

        /// <summary>
        /// 剩余量，等于购买量减用量，最小为 0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remain")]
        public long? Remain{ get; set; }

        /// <summary>
        /// 共享账号列表，不含订单账号，不重复。无共享或无有效订单时为空数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedAppList")]
        public ClusterDefendQuotaShareApp[] SharedAppList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HasOrder", this.HasOrder);
            this.SetParamSimple(map, prefix + "IsTrial", this.IsTrial);
            this.SetParamSimple(map, prefix + "ElasticEnabled", this.ElasticEnabled);
            this.SetParamSimple(map, prefix + "OwnerAppID", this.OwnerAppID);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerNickName", this.OwnerNickName);
            this.SetParamSimple(map, prefix + "CanExpand", this.CanExpand);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "Used", this.Used);
            this.SetParamSimple(map, prefix + "Remain", this.Remain);
            this.SetParamArrayObj(map, prefix + "SharedAppList.", this.SharedAppList);
        }
    }
}

