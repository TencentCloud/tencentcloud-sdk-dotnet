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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class DescribeTWeSeeSubscriptionResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>套餐规格</p><p>枚举值：</p><ul><li>BASIC： 包年包月基础版</li><li>ADVANCED： 包年包月高级版</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTier")]
        public string ServiceTier{ get; set; }

        /// <summary>
        /// <p>到期时间，秒级时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public long? ExpireTime{ get; set; }

        /// <summary>
        /// <p>启用状态，<code>true</code> 为开启，<code>false</code> 为关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>订阅状态。可能取值：</p><ul><li><code>NORMAL</code>：正常</li><li><code>ISOLATED</code>：隔离</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>视觉理解配置（适用于视频理解、图片理解）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComprehensionConfig")]
        public SeeComprehensionConfig ComprehensionConfig{ get; set; }

        /// <summary>
        /// <p>视频语义浓缩配置（适用于视频语义浓缩）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompHighlightConfig")]
        public SeeCompHighlightConfig CompHighlightConfig{ get; set; }

        /// <summary>
        /// <p>云存事件 ID 过滤规则配置项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventIdFilterConfig")]
        public SeeEventIdFilterConfig EventIdFilterConfig{ get; set; }

        /// <summary>
        /// <p>每日与每周总结配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummarizeConfig")]
        public SeeSummarizeConfig SummarizeConfig{ get; set; }

        /// <summary>
        /// <p>当前周期内的额度总量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreditsQuota")]
        public float? CreditsQuota{ get; set; }

        /// <summary>
        /// <p>当前周期内的已使用额度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreditsUsed")]
        public float? CreditsUsed{ get; set; }

        /// <summary>
        /// <p>额度刷新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaRefreshTime")]
        public long? QuotaRefreshTime{ get; set; }

        /// <summary>
        /// <p>当前周期基础能力总额度（已废弃，当 ServiceTier=BASIC 时，取值等于 CreditsQuota）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaBasic")]
        public long? QuotaBasic{ get; set; }

        /// <summary>
        /// <p>当前周期基础能力已用额度（已废弃，当 ServiceTier=BASIC 时，取值等于 CreditsUsed 向下取整）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaUsedBasic")]
        public long? QuotaUsedBasic{ get; set; }

        /// <summary>
        /// <p>当前周期高级能力总额度（已废弃，当 ServiceTier=ADVANCED 时，取值等于 CreditsQuota）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaAdvanced")]
        public long? QuotaAdvanced{ get; set; }

        /// <summary>
        /// <p>当前周期高级能力已用额度（已废弃，当 ServiceTier=ADVANCED 时，取值等于 CreditsUsed 向下取整）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaUsedAdvanced")]
        public long? QuotaUsedAdvanced{ get; set; }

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
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ServiceTier", this.ServiceTier);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "ComprehensionConfig.", this.ComprehensionConfig);
            this.SetParamObj(map, prefix + "CompHighlightConfig.", this.CompHighlightConfig);
            this.SetParamObj(map, prefix + "EventIdFilterConfig.", this.EventIdFilterConfig);
            this.SetParamObj(map, prefix + "SummarizeConfig.", this.SummarizeConfig);
            this.SetParamSimple(map, prefix + "CreditsQuota", this.CreditsQuota);
            this.SetParamSimple(map, prefix + "CreditsUsed", this.CreditsUsed);
            this.SetParamSimple(map, prefix + "QuotaRefreshTime", this.QuotaRefreshTime);
            this.SetParamSimple(map, prefix + "QuotaBasic", this.QuotaBasic);
            this.SetParamSimple(map, prefix + "QuotaUsedBasic", this.QuotaUsedBasic);
            this.SetParamSimple(map, prefix + "QuotaAdvanced", this.QuotaAdvanced);
            this.SetParamSimple(map, prefix + "QuotaUsedAdvanced", this.QuotaUsedAdvanced);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

