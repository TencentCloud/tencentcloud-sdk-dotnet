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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class VoiceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>音色ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceId")]
        public string VoiceId{ get; set; }

        /// <summary>
        /// <p>音色名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>音色描述信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>音色类别</p><p>枚举值：</p><ul><li>system： 系统音色</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// <p>性别</p><p>枚举值：</p><ul><li>male： 男</li><li>female： 女</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public string Gender{ get; set; }

        /// <summary>
        /// <p>年龄</p><p>枚举值：</p><ul><li>child： 儿童</li><li>teenager： 少年</li><li>youth： 青年</li><li>middle_aged： 中年</li><li>senior： 老年</li><li>unknown： 未知</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Age")]
        public string Age{ get; set; }

        /// <summary>
        /// <p>支持语种列表</p><p>如：en</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Languages")]
        public string[] Languages{ get; set; }

        /// <summary>
        /// <p>试听音频URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioUrl")]
        public string AudioUrl{ get; set; }

        /// <summary>
        /// <p>标签列表</p><p>如：温柔</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public string[] Labels{ get; set; }

        /// <summary>
        /// <p>推荐场景</p><p>如：教育</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scenes")]
        public string[] Scenes{ get; set; }

        /// <summary>
        /// <p>音色所属引擎</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Engine")]
        public string Engine{ get; set; }

        /// <summary>
        /// <p>音色创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>音色信息更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VoiceId", this.VoiceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
            this.SetParamSimple(map, prefix + "Age", this.Age);
            this.SetParamArraySimple(map, prefix + "Languages.", this.Languages);
            this.SetParamSimple(map, prefix + "AudioUrl", this.AudioUrl);
            this.SetParamArraySimple(map, prefix + "Labels.", this.Labels);
            this.SetParamArraySimple(map, prefix + "Scenes.", this.Scenes);
            this.SetParamSimple(map, prefix + "Engine", this.Engine);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
        }
    }
}

