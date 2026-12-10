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

namespace TencentCloud.Hunyuan.V20230901.Models
{
    using System.Collections.Generic;

    public class SubmitHunyuanImageJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文本描述。 
        /// 算法将根据输入的文本智能生成与之相关的图像。 
        /// 不能为空，推荐使用中文。最多可传1024个 utf-8 字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// 反向提示词。 
        /// 推荐使用中文。最多可传1024个 utf-8 字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NegativePrompt")]
        public string NegativePrompt{ get; set; }

        /// <summary>
        /// 绘画风格。
        /// 请在 [混元生图风格列表](https://cloud.tencent.com/document/product/1729/105846) 中选择期望的风格，传入风格编号。
        /// 不传默认不指定风格。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Style")]
        public string Style{ get; set; }

        /// <summary>
        /// 生成图分辨率。
        /// 支持生成以下分辨率的图片：768:768（1:1）、768:1024（3:4）、1024:768（4:3）、1024:1024（1:1）、720:1280（9:16）、1280:720（16:9）、768:1280（3:5）、1280:768（5:3），不传默认使用1024:1024。
        /// 如果上传 ContentImage 参考图，分辨率仅支持：768:768（1:1）、768:1024（3:4）、1024:768（4:3）、1024:1024（1:1），不传将自动适配分辨率。如果参考图被用于做风格转换，将生成保持原图长宽比例且长边为1024的图片，指定的分辨率不生效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// 图片生成数量。
        /// 支持1 ~ 4张，默认生成1张。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Num")]
        public long? Num{ get; set; }

        /// <summary>
        /// 超分选项，默认不做超分，可选开启。
        ///  x2：2倍超分
        ///  x4：4倍超分
        /// 在 Resolution 的基础上按比例提高分辨率，例如1024:1024开启2倍超分后将得到2048:2048。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Clarity")]
        public string Clarity{ get; set; }

        /// <summary>
        /// 用于引导内容的参考图。
        /// 图片限制：单边分辨率小于5000，转成 Base64 字符串后小于 8MB，格式支持 jpg、jpeg、png。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentImage")]
        public Image ContentImage{ get; set; }

        /// <summary>
        /// prompt 扩写开关。1为开启，0为关闭，不传默认开启。
        /// 开启扩写后，将自动扩写原始输入的 prompt 并使用扩写后的 prompt 生成图片，返回生成图片结果时将一并返回扩写后的 prompt 文本。
        /// 如果关闭扩写，将直接使用原始输入的 prompt 生成图片。如果上传了参考图，扩写关闭不生效，将保持开启。
        /// 建议开启，在多数场景下可提升生成图片效果、丰富生成图片细节。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Revise")]
        public long? Revise{ get; set; }

        /// <summary>
        /// 随机种子，默认随机。
        /// 不传：随机种子生成。
        /// 正数：固定种子生成。
        /// 扩写开启时固定种子不生效，将保持随机。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Seed")]
        public long? Seed{ get; set; }

        /// <summary>
        /// 为生成结果图添加显式水印标识的开关，默认为1。  
        /// 1：添加。  
        /// 0：不添加。  
        /// 其他数值：默认按1处理。  
        /// 建议您使用显著标识来提示结果图使用了 AI 绘画技术，是 AI 生成的图片。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogoAdd")]
        public long? LogoAdd{ get; set; }

        /// <summary>
        /// 标识内容设置。
        /// 默认在生成结果图右下角添加“图片由 AI 生成”字样，您可根据自身需要替换为其他的标识图片。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogoParam")]
        public LogoParam LogoParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "NegativePrompt", this.NegativePrompt);
            this.SetParamSimple(map, prefix + "Style", this.Style);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "Num", this.Num);
            this.SetParamSimple(map, prefix + "Clarity", this.Clarity);
            this.SetParamObj(map, prefix + "ContentImage.", this.ContentImage);
            this.SetParamSimple(map, prefix + "Revise", this.Revise);
            this.SetParamSimple(map, prefix + "Seed", this.Seed);
            this.SetParamSimple(map, prefix + "LogoAdd", this.LogoAdd);
            this.SetParamObj(map, prefix + "LogoParam.", this.LogoParam);
        }
    }
}

