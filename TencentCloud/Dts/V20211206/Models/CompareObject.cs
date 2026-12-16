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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class CompareObject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>对象模式 整实例-all,部分对象-partial</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectMode")]
        public string ObjectMode{ get; set; }

        /// <summary>
        /// <p>对象列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectItems")]
        public CompareObjectItem[] ObjectItems{ get; set; }

        /// <summary>
        /// <p>高级对象类型，目前只支持mongodb链路。如index(索引),shardkey(片键),schema(库表)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedObjects")]
        public string[] AdvancedObjects{ get; set; }

        /// <summary>
        /// <p>透传额外参数，支持redis链路在一致性校验时可设置迁移过滤规则的子集。透传示例：<br>{<br>    &quot;Key&quot;: &quot;ComparePrefixCollect&quot;,    //需要校验的key前缀，集合元素必须小于等于配置迁移任务中PrefixCollect元素，若不传默认为PrefixCollect<br>    &quot;Value&quot;: &quot;["prefix-1","prefix-2"]&quot;    //key前缀值，值为array字符串<br>},<br>{<br>    &quot;Key&quot;: &quot;ComparePrefixFilter&quot;,    //校验时需要过滤的key前缀，集合元素必须大于等于配置迁移任务中PrefixFilter元素，若不传默认为PrefixFilter<br>    &quot;Value&quot;: &quot;["prefix-1","prefix-2","prefix-3","prefix-4"]&quot;    //key前缀值，值为array字符串<br>}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraAttr")]
        public CompareKeyValuePairOpt[] ExtraAttr{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ObjectMode", this.ObjectMode);
            this.SetParamArrayObj(map, prefix + "ObjectItems.", this.ObjectItems);
            this.SetParamArraySimple(map, prefix + "AdvancedObjects.", this.AdvancedObjects);
            this.SetParamArrayObj(map, prefix + "ExtraAttr.", this.ExtraAttr);
        }
    }
}

