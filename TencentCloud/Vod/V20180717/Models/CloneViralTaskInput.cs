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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class CloneViralTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>爆款复刻输入文件信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileInfos")]
        public CloneViralInputFileInfo[] FileInfos{ get; set; }

        /// <summary>
        /// <p>生成模式。</p><p>枚举值：</p><ul><li>script： 脚本级爆款复刻。</li><li>motion： 动作级爆款复刻。</li></ul><p>默认值：script</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>产品信息。当生成模式 为 script 和 motion 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public CloneViralProduct Product{ get; set; }

        /// <summary>
        /// <p>内容/风格相关参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public CloneViralContent Content{ get; set; }

        /// <summary>
        /// <p>模特形象相关参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persona")]
        public CloneViralPersona Persona{ get; set; }

        /// <summary>
        /// <p>其他参考素材（如背景、服装）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reference")]
        public CloneViralReference Reference{ get; set; }

        /// <summary>
        /// <p>输出配置信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputConfig")]
        public CloneViralOutputConfig OutputConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "FileInfos.", this.FileInfos);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamObj(map, prefix + "Product.", this.Product);
            this.SetParamObj(map, prefix + "Content.", this.Content);
            this.SetParamObj(map, prefix + "Persona.", this.Persona);
            this.SetParamObj(map, prefix + "Reference.", this.Reference);
            this.SetParamObj(map, prefix + "OutputConfig.", this.OutputConfig);
        }
    }
}

