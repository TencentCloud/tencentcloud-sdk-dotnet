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

    public class TraceData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 溯源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceId")]
        public string TraceId{ get; set; }

        /// <summary>
        /// 企业ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpId")]
        public ulong? CorpId{ get; set; }

        /// <summary>
        /// 码类型 0: 批次, 1: 码, 2: 生产任务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public ulong? Type{ get; set; }

        /// <summary>
        /// 码值，跟码类型一一对应
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public string Code{ get; set; }

        /// <summary>
        /// 排序，在Phase相同情况下，值越小排名靠前
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rank")]
        public ulong? Rank{ get; set; }

        /// <summary>
        /// 溯源阶段 0:商品 1:通用 2:生产溯源 3:销售溯源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phase")]
        public ulong? Phase{ get; set; }

        /// <summary>
        /// 溯源环节名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhaseName")]
        public string PhaseName{ get; set; }

        /// <summary>
        /// 溯源时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceTime")]
        public string TraceTime{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 上链状态 0: 未上链 1: 上链中 2: 已上链 -1: 异常
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainStatus")]
        public ulong? ChainStatus{ get; set; }

        /// <summary>
        /// 上链时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainTime")]
        public string ChainTime{ get; set; }

        /// <summary>
        /// 上链数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainData")]
        public ChainData ChainData{ get; set; }

        /// <summary>
        /// 溯源阶段配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhaseData")]
        public PhaseData PhaseData{ get; set; }

        /// <summary>
        /// 溯源阶段状态 0: 无效, 1: 有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceItems")]
        public TraceItem[] TraceItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TraceId", this.TraceId);
            this.SetParamSimple(map, prefix + "CorpId", this.CorpId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Rank", this.Rank);
            this.SetParamSimple(map, prefix + "Phase", this.Phase);
            this.SetParamSimple(map, prefix + "PhaseName", this.PhaseName);
            this.SetParamSimple(map, prefix + "TraceTime", this.TraceTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ChainStatus", this.ChainStatus);
            this.SetParamSimple(map, prefix + "ChainTime", this.ChainTime);
            this.SetParamObj(map, prefix + "ChainData.", this.ChainData);
            this.SetParamObj(map, prefix + "PhaseData.", this.PhaseData);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "TraceItems.", this.TraceItems);
        }
    }
}

