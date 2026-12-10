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

namespace TencentCloud.Trp.V20210515.Models
{
    using System.Collections.Generic;

    public class UsageQuota : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 企业ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpId")]
        public ulong? CorpId{ get; set; }

        /// <summary>
        /// 商户配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FactoryCnt")]
        public long? FactoryCnt{ get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemCnt")]
        public long? ItemCnt{ get; set; }

        /// <summary>
        /// 溯源码量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrackCnt")]
        public long? TrackCnt{ get; set; }

        /// <summary>
        /// 营销码额度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SaleCnt")]
        public long? SaleCnt{ get; set; }

        /// <summary>
        /// 区块链上链次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainCnt")]
        public long? ChainCnt{ get; set; }

        /// <summary>
        /// 风险检测次数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCnt")]
        [System.Obsolete]
        public long? RiskCnt{ get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CorpId", this.CorpId);
            this.SetParamSimple(map, prefix + "FactoryCnt", this.FactoryCnt);
            this.SetParamSimple(map, prefix + "ItemCnt", this.ItemCnt);
            this.SetParamSimple(map, prefix + "TrackCnt", this.TrackCnt);
            this.SetParamSimple(map, prefix + "SaleCnt", this.SaleCnt);
            this.SetParamSimple(map, prefix + "ChainCnt", this.ChainCnt);
            this.SetParamSimple(map, prefix + "RiskCnt", this.RiskCnt);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

