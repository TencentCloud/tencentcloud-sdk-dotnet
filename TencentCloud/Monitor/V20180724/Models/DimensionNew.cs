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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DimensionNew : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>维度 key 标示，后台英文名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>维度 key 名称，中英文前台展示名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>是否必选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRequired")]
        public bool? IsRequired{ get; set; }

        /// <summary>
        /// <p>支持的操作符列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operators")]
        public Operator[] Operators{ get; set; }

        /// <summary>
        /// <p>是否支持多选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsMultiple")]
        public bool? IsMultiple{ get; set; }

        /// <summary>
        /// <p>创建后是否可以修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsMutable")]
        public bool? IsMutable{ get; set; }

        /// <summary>
        /// <p>是否展示给用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsVisible")]
        public bool? IsVisible{ get; set; }

        /// <summary>
        /// <p>能否用来过滤策略列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanFilterPolicy")]
        public bool? CanFilterPolicy{ get; set; }

        /// <summary>
        /// <p>能否用来过滤告警历史</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanFilterHistory")]
        public bool? CanFilterHistory{ get; set; }

        /// <summary>
        /// <p>能否作为聚合维度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanGroupBy")]
        public bool? CanGroupBy{ get; set; }

        /// <summary>
        /// <p>是否必须作为聚合维度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MustGroupBy")]
        public bool? MustGroupBy{ get; set; }

        /// <summary>
        /// <p>前端翻译要替换的 key</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowValueReplace")]
        public string ShowValueReplace{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "IsRequired", this.IsRequired);
            this.SetParamArrayObj(map, prefix + "Operators.", this.Operators);
            this.SetParamSimple(map, prefix + "IsMultiple", this.IsMultiple);
            this.SetParamSimple(map, prefix + "IsMutable", this.IsMutable);
            this.SetParamSimple(map, prefix + "IsVisible", this.IsVisible);
            this.SetParamSimple(map, prefix + "CanFilterPolicy", this.CanFilterPolicy);
            this.SetParamSimple(map, prefix + "CanFilterHistory", this.CanFilterHistory);
            this.SetParamSimple(map, prefix + "CanGroupBy", this.CanGroupBy);
            this.SetParamSimple(map, prefix + "MustGroupBy", this.MustGroupBy);
            this.SetParamSimple(map, prefix + "ShowValueReplace", this.ShowValueReplace);
        }
    }
}

