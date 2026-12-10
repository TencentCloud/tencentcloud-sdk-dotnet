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

namespace TencentCloud.Ims.V20201229.Models
{
    using System.Collections.Generic;

    public class OcrHitInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>标识模型命中还是关键词命中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>命中关键词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>自定义词库名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LibName")]
        public string LibName{ get; set; }

        /// <summary>
        /// <p>位置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Positions")]
        public Positions[] Positions{ get; set; }

        /// <summary>
        /// <p>命中标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "LibName", this.LibName);
            this.SetParamArrayObj(map, prefix + "Positions.", this.Positions);
            this.SetParamSimple(map, prefix + "Label", this.Label);
        }
    }
}

