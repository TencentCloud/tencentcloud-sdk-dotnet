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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class CreateApmPrometheusRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>指标匹配规则名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>规则生效的应用。作用全部应用就传空字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>指标匹配类型：0精准匹配，1前缀匹配，2后缀匹配</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricMatchType")]
        public long? MetricMatchType{ get; set; }

        /// <summary>
        /// <p>客户定义的命中指标名规则。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricNameRule")]
        public string MetricNameRule{ get; set; }

        /// <summary>
        /// <p>业务系统ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>是否追加资源属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppendResourceAttributes")]
        public bool? AppendResourceAttributes{ get; set; }

        /// <summary>
        /// 归属的关联记录 ID，0 或不传表示跟随默认关联
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssociationId")]
        public long? AssociationId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "MetricMatchType", this.MetricMatchType);
            this.SetParamSimple(map, prefix + "MetricNameRule", this.MetricNameRule);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "AppendResourceAttributes", this.AppendResourceAttributes);
            this.SetParamSimple(map, prefix + "AssociationId", this.AssociationId);
        }
    }
}

