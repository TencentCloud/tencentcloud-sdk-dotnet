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

    public class TraceItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 字段名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 字段值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// 字段类型
        /// text:文本类型, 
        /// longtext:长文本类型, banner:单图片类型, image:多图片类型,
        /// video:视频类型,
        /// mp:小程序类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 多个值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public string[] Values{ get; set; }

        /// <summary>
        /// 只读
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnly")]
        public bool? ReadOnly{ get; set; }

        /// <summary>
        /// 扫码展示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hidden")]
        public bool? Hidden{ get; set; }

        /// <summary>
        /// 类型标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 扩展字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ext")]
        public string Ext{ get; set; }

        /// <summary>
        /// 额外属性
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attrs")]
        public TraceItem[] Attrs{ get; set; }

        /// <summary>
        /// 子页面，只读
        /// </summary>
        [Newtonsoft.Json.JsonProperty("List")]
        public TraceData[] List{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArraySimple(map, prefix + "Values.", this.Values);
            this.SetParamSimple(map, prefix + "ReadOnly", this.ReadOnly);
            this.SetParamSimple(map, prefix + "Hidden", this.Hidden);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Ext", this.Ext);
            this.SetParamArrayObj(map, prefix + "Attrs.", this.Attrs);
            this.SetParamArrayObj(map, prefix + "List.", this.List);
        }
    }
}

