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

namespace TencentCloud.Tke.V20220501.Models
{
    using System.Collections.Generic;

    public class CreateNodePoolRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>节点池名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>节点池类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>节点  Labels</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public Label[] Labels{ get; set; }

        /// <summary>
        /// <p>节点污点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Taints")]
        public Taint[] Taints{ get; set; }

        /// <summary>
        /// <p>节点标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagSpecification[] Tags{ get; set; }

        /// <summary>
        /// <p>是否开启删除保护</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletionProtection")]
        public bool? DeletionProtection{ get; set; }

        /// <summary>
        /// <p>节点是否默认不可调度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unschedulable")]
        public bool? Unschedulable{ get; set; }

        /// <summary>
        /// <p>原生节点池创建参数（Type字段设置为Native时需填写）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Native")]
        public CreateNativeNodePoolParam Native{ get; set; }

        /// <summary>
        /// <p>节点 Annotation 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Annotations")]
        public Annotation[] Annotations{ get; set; }

        /// <summary>
        /// <p>跳过校验选项，支持 &quot;VpcDnsCheck&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipValidateOptions")]
        public string[] SkipValidateOptions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "Labels.", this.Labels);
            this.SetParamArrayObj(map, prefix + "Taints.", this.Taints);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "DeletionProtection", this.DeletionProtection);
            this.SetParamSimple(map, prefix + "Unschedulable", this.Unschedulable);
            this.SetParamObj(map, prefix + "Native.", this.Native);
            this.SetParamArrayObj(map, prefix + "Annotations.", this.Annotations);
            this.SetParamArraySimple(map, prefix + "SkipValidateOptions.", this.SkipValidateOptions);
        }
    }
}

