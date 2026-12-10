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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class LimitRuleV2 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitRuleID")]
        public long? LimitRuleID{ get; set; }

        /// <summary>
        /// 规则名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }

        /// <summary>
        /// 规则开关，0表示关闭，1表示开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TsVersion")]
        public long? TsVersion{ get; set; }

        /// <summary>
        /// 限流对象，API或Domain
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitObject")]
        public string LimitObject{ get; set; }

        /// <summary>
        /// 限流方法名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitMethod")]
        public LimitMethod LimitMethod{ get; set; }

        /// <summary>
        /// 路径
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitPaths")]
        public LimitPath LimitPaths{ get; set; }

        /// <summary>
        /// Header参数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitHeaders")]
        public LimitHeader[] LimitHeaders{ get; set; }

        /// <summary>
        /// 限流窗口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitWindow")]
        public LimitWindow LimitWindow{ get; set; }

        /// <summary>
        /// 限流策略，0:观察,1:拦截，2:人机
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitStrategy")]
        public long? LimitStrategy{ get; set; }

        /// <summary>
        /// Header参数名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitHeaderName")]
        public LimitHeaderName LimitHeaderName{ get; set; }

        /// <summary>
        /// Get参数名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GetParamsName")]
        public MatchOption GetParamsName{ get; set; }

        /// <summary>
        /// Get参数值
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GetParamsValue")]
        public MatchOption GetParamsValue{ get; set; }

        /// <summary>
        /// Post参数名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostParamsName")]
        public MatchOption PostParamsName{ get; set; }

        /// <summary>
        /// Post参数值
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostParamsValue")]
        public MatchOption PostParamsValue{ get; set; }

        /// <summary>
        /// Ip属地
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpLocation")]
        public MatchOption IpLocation{ get; set; }

        /// <summary>
        /// 重定向信息，当LimitStrategy为2时，此字段不为空
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectInfo")]
        public RedirectInfo RedirectInfo{ get; set; }

        /// <summary>
        /// 拦截页面，0表示429，否则为BlockPageID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockPage")]
        public long? BlockPage{ get; set; }

        /// <summary>
        /// 限流对象来源，0：手动填写，1：API资产
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectSrc")]
        public long? ObjectSrc{ get; set; }

        /// <summary>
        /// 是否共享配额，只有当对象为URL时有效，false表示URL独享配额，true表示所有URL共享配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaShare")]
        public bool? QuotaShare{ get; set; }

        /// <summary>
        /// 路径选项,可配置每个路径的请求方法
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathsOption")]
        public PathItem[] PathsOption{ get; set; }

        /// <summary>
        /// 574新增需求，限流执行顺序，0：默认情况，限流优先，1：安全防护优先
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public long? Order{ get; set; }

        /// <summary>
        /// 统一匹配条件列表，复用ACL自定义策略结构，条件数量上限10条
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchConditions")]
        public Strategy[] MatchConditions{ get; set; }

        /// <summary>
        /// 条件间逻辑：and(默认)/or
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionLogic")]
        public string ConditionLogic{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LimitRuleID", this.LimitRuleID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "TsVersion", this.TsVersion);
            this.SetParamSimple(map, prefix + "LimitObject", this.LimitObject);
            this.SetParamObj(map, prefix + "LimitMethod.", this.LimitMethod);
            this.SetParamObj(map, prefix + "LimitPaths.", this.LimitPaths);
            this.SetParamArrayObj(map, prefix + "LimitHeaders.", this.LimitHeaders);
            this.SetParamObj(map, prefix + "LimitWindow.", this.LimitWindow);
            this.SetParamSimple(map, prefix + "LimitStrategy", this.LimitStrategy);
            this.SetParamObj(map, prefix + "LimitHeaderName.", this.LimitHeaderName);
            this.SetParamObj(map, prefix + "GetParamsName.", this.GetParamsName);
            this.SetParamObj(map, prefix + "GetParamsValue.", this.GetParamsValue);
            this.SetParamObj(map, prefix + "PostParamsName.", this.PostParamsName);
            this.SetParamObj(map, prefix + "PostParamsValue.", this.PostParamsValue);
            this.SetParamObj(map, prefix + "IpLocation.", this.IpLocation);
            this.SetParamObj(map, prefix + "RedirectInfo.", this.RedirectInfo);
            this.SetParamSimple(map, prefix + "BlockPage", this.BlockPage);
            this.SetParamSimple(map, prefix + "ObjectSrc", this.ObjectSrc);
            this.SetParamSimple(map, prefix + "QuotaShare", this.QuotaShare);
            this.SetParamArrayObj(map, prefix + "PathsOption.", this.PathsOption);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamArrayObj(map, prefix + "MatchConditions.", this.MatchConditions);
            this.SetParamSimple(map, prefix + "ConditionLogic", this.ConditionLogic);
        }
    }
}

