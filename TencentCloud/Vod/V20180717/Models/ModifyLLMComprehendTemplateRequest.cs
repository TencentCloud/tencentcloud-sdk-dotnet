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

    public class ModifyLLMComprehendTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>大模型理解模板的唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }

        /// <summary>
        /// <p><b>点播<a href="/document/product/266/14574">应用</a> ID。从2023年12月25日起开通点播的客户，如访问点播应用中的资源（无论是默认应用还是新创建的应用），必须将该字段填写为应用 ID。</b></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// <p>大模型解析模板名称，长度限制：64 个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>大模型解析模板描述信息，长度限制：256 个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>解析模型，可选值为：</p><ul><li>Basic: 基础模型</li><li>Pro: 优化模型</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>分段摘要解析配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public LLMComprehendSummaryForUpdate Summary{ get; set; }

        /// <summary>
        /// <p>文本转录解析配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Asr")]
        public LLMComprehendAsrForUpdate Asr{ get; set; }

        /// <summary>
        /// <p>人脸识别配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceRecognition")]
        public LLMComprehendFaceRecognitionForUpdate FaceRecognition{ get; set; }

        /// <summary>
        /// <p>DNA解析配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DNA")]
        public LLMComprehendDNA DNA{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamObj(map, prefix + "Summary.", this.Summary);
            this.SetParamObj(map, prefix + "Asr.", this.Asr);
            this.SetParamObj(map, prefix + "FaceRecognition.", this.FaceRecognition);
            this.SetParamObj(map, prefix + "DNA.", this.DNA);
        }
    }
}

