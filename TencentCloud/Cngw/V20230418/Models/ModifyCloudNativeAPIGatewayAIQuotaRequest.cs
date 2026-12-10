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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class ModifyCloudNativeAPIGatewayAIQuotaRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关实例Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>配额id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>配额类型</p><p>枚举值：</p><ul><li>RequestCount： 请求数</li><li>TotalToken： token 数</li><li>Cost： 成本</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// <p>配额周期单位</p><p>枚举值：</p><ul><li>Day： 天</li><li>Week： 周</li><li>Month： 月</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodUnit")]
        public string PeriodUnit{ get; set; }

        /// <summary>
        /// <p>配额</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public ulong? QuotaLimit{ get; set; }

        /// <summary>
        /// <p>启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>配额超限行为</p><p>枚举值：</p><ul><li>Reject： 拒绝请求</li><li>AllowOverage： 允许超支</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedAction")]
        public string ExceedAction{ get; set; }

        /// <summary>
        /// <p>缓存是否计入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheHitStat")]
        public string CacheHitStat{ get; set; }

        /// <summary>
        /// <p>某资源的子资源范围</p><p>枚举值：</p><ul><li>All： 某资源的全部子资源</li><li>Specified： 某资源的指定子资源</li></ul><p>默认值：All</p><p>Scope 切换时必传（All / Specified）；不传表示不切换</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// <p>资源名称</p><p>枚举值：</p><ul><li>ModelService： 模型服务</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResourceType")]
        public string SubResourceType{ get; set; }

        /// <summary>
        /// <p>子资源信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubResources")]
        public AIGWQuotaSubItem[] SubResources{ get; set; }

        /// <summary>
        /// <p>是否设置超量百分比，仅 Consumer 的 AllowOverage 场景可用；ConsumerGroup 必须为 false。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetExceedPercentage")]
        public bool? SetExceedPercentage{ get; set; }

        /// <summary>
        /// <p>超量百分比，仅 Consumer 开启 SetExceedPercentage 时设置，范围 1～100；ConsumerGroup 不支持超量百分比。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceedPercentage")]
        public ulong? ExceedPercentage{ get; set; }

        /// <summary>
        /// <p>月度结转开关，默认 false。仅 PeriodUnit=Month 且 ResourceType=Consumer 且 SubResourceType=ModelService 且 Scope=All 时允许传 true。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryOverEnabled")]
        public bool? QuotaCarryOverEnabled{ get; set; }

        /// <summary>
        /// <p>月度结转开关，默认 false。仅 PeriodUnit=Month 且 ResourceType=Consumer 且 SubResourceType=ModelService 且 Scope=All 时允许传 true。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaCarryOverLimit")]
        public ulong? QuotaCarryOverLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "PeriodUnit", this.PeriodUnit);
            this.SetParamSimple(map, prefix + "QuotaLimit", this.QuotaLimit);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "ExceedAction", this.ExceedAction);
            this.SetParamSimple(map, prefix + "CacheHitStat", this.CacheHitStat);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "SubResourceType", this.SubResourceType);
            this.SetParamArrayObj(map, prefix + "SubResources.", this.SubResources);
            this.SetParamSimple(map, prefix + "SetExceedPercentage", this.SetExceedPercentage);
            this.SetParamSimple(map, prefix + "ExceedPercentage", this.ExceedPercentage);
            this.SetParamSimple(map, prefix + "QuotaCarryOverEnabled", this.QuotaCarryOverEnabled);
            this.SetParamSimple(map, prefix + "QuotaCarryOverLimit", this.QuotaCarryOverLimit);
        }
    }
}

