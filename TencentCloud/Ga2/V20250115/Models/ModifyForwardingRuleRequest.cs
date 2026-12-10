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

namespace TencentCloud.Ga2.V20250115.Models
{
    using System.Collections.Generic;

    public class ModifyForwardingRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>全球加速实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalAcceleratorId")]
        public string GlobalAcceleratorId{ get; set; }

        /// <summary>
        /// <p>监听器ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// <p>策略ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForwardingPolicyId")]
        public string ForwardingPolicyId{ get; set; }

        /// <summary>
        /// <p>七层转发规则ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForwardingRuleId")]
        public string ForwardingRuleId{ get; set; }

        /// <summary>
        /// <p>七层转发规则条件信息。</p><p>入参限制：数组长度不能超过1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleConditions")]
        public RuleCondition[] RuleConditions{ get; set; }

        /// <summary>
        /// <p>七层转发规则行为信息。</p><p>入参限制：数组长度不能超过1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleActions")]
        public RuleAction[] RuleActions{ get; set; }

        /// <summary>
        /// <p>回源Header信息。</p><p>入参限制：数组长度在1-5。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginHeaders")]
        public OriginHeader[] OriginHeaders{ get; set; }

        /// <summary>
        /// <p>是否开启回源sni。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableOriginSni")]
        public bool? EnableOriginSni{ get; set; }

        /// <summary>
        /// <p>回源sni。</p><p>入参限制：长度不能超过80。</p><p>当开启回源sni时，此字段必传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginSni")]
        public string OriginSni{ get; set; }

        /// <summary>
        /// <p>回源host。</p><p>入参限制：长度不能超过80。</p><p>当开启回源sni时，此字段必传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginHost")]
        public string OriginHost{ get; set; }

        /// <summary>
        /// <p>源站响应头</p><p>入参限制：数组长度不能超过5。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseHeaders")]
        public ResponseHeaders[] ResponseHeaders{ get; set; }

        /// <summary>
        /// <p>删除源站响应头</p><p>入参限制：数组长度不能超过5。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HideResponseHeaders")]
        public HideResponseHeaders[] HideResponseHeaders{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GlobalAcceleratorId", this.GlobalAcceleratorId);
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "ForwardingPolicyId", this.ForwardingPolicyId);
            this.SetParamSimple(map, prefix + "ForwardingRuleId", this.ForwardingRuleId);
            this.SetParamArrayObj(map, prefix + "RuleConditions.", this.RuleConditions);
            this.SetParamArrayObj(map, prefix + "RuleActions.", this.RuleActions);
            this.SetParamArrayObj(map, prefix + "OriginHeaders.", this.OriginHeaders);
            this.SetParamSimple(map, prefix + "EnableOriginSni", this.EnableOriginSni);
            this.SetParamSimple(map, prefix + "OriginSni", this.OriginSni);
            this.SetParamSimple(map, prefix + "OriginHost", this.OriginHost);
            this.SetParamArrayObj(map, prefix + "ResponseHeaders.", this.ResponseHeaders);
            this.SetParamArrayObj(map, prefix + "HideResponseHeaders.", this.HideResponseHeaders);
        }
    }
}

