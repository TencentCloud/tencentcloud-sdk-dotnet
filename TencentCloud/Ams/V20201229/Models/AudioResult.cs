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

namespace TencentCloud.Ams.V20201229.Models
{
    using System.Collections.Generic;

    public class AudioResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>该字段用于返回审核内容是否命中审核模型；取值：0（<strong>未命中</strong>）、1（<strong>命中</strong>）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitFlag")]
        public long? HitFlag{ get; set; }

        /// <summary>
        /// <p>该字段用于返回检测结果所对应的恶意标签。<br>返回值：<strong>Normal</strong>：正常，<strong>Porn</strong>：色情，<strong>Abuse</strong>：谩骂，<strong>Ad</strong>：广告，<strong>Custom</strong>：自定义违规；以及其他令人反感、不安全或不适宜的内容类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// <p>该字段用于返回后续操作建议。当您获取到判定结果后，返回值表示具体的后续建议操作。<br><br>返回值：<strong>Block</strong>：建议屏蔽，<strong>Review</strong> ：建议人工复审，<strong>Pass</strong>：建议通过</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// <p>该字段用于返回当前标签下的置信度，取值范围：0（<strong>置信度最低</strong>）-100（<strong>置信度最高</strong> ），越高代表文本越有可能属于当前返回的标签；如：<em>色情 99</em>，则表明该文本非常有可能属于色情内容。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Score")]
        public long? Score{ get; set; }

        /// <summary>
        /// <p>该字段用于返回音频文件经ASR识别后的文本信息。最长可识别<strong>5小时</strong>的音频文件，若超出时长限制，接口将会报错。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>该字段用于返回审核结果的访问链接（URL）。<br>备注：链接默认有效期为12小时。如果您需要更长时效的链接，请使用<a href="https://cloud.tencent.com/document/product/1265/104001">COS预签名</a>功能更新签名时效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>该字段用于返回音频文件的时长，单位为毫秒。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public string Duration{ get; set; }

        /// <summary>
        /// <p>该字段用于返回额外附加信息，不同客户或Biztype下返回信息不同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extra")]
        public string Extra{ get; set; }

        /// <summary>
        /// <p>该字段用于返回音频文件经ASR识别后产生的文本的详细审核结果。具体结果内容请参见AudioResultDetailLanguageResult数据结构的细节描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextResults")]
        public AudioResultDetailTextResult[] TextResults{ get; set; }

        /// <summary>
        /// <p>该字段用于返回音频文件呻吟检测的详细审核结果。具体结果内容请参见AudioResultDetailMoanResult数据结构的细节描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MoanResults")]
        public AudioResultDetailMoanResult[] MoanResults{ get; set; }

        /// <summary>
        /// <p>该字段用于返回音频小语种检测的详细审核结果。具体结果内容请参见AudioResultDetailLanguageResult数据结构的细节描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LanguageResults")]
        public AudioResultDetailLanguageResult[] LanguageResults{ get; set; }

        /// <summary>
        /// <p>该字段用于返回当前标签（Lable）下的二级标签。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubLabel")]
        public string SubLabel{ get; set; }

        /// <summary>
        /// <p>识别类标签结果信息列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecognitionResults")]
        public RecognitionResult[] RecognitionResults{ get; set; }

        /// <summary>
        /// <p>说话人结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerResults")]
        public SpeakerResults[] SpeakerResults{ get; set; }

        /// <summary>
        /// <p>歌曲识别结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelResults")]
        public LabelResults[] LabelResults{ get; set; }

        /// <summary>
        /// <p>出行结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TravelResults")]
        public TravelResults[] TravelResults{ get; set; }

        /// <summary>
        /// <p>三级标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubTag")]
        public string SubTag{ get; set; }

        /// <summary>
        /// <p>三级标签码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubTagCode")]
        public string SubTagCode{ get; set; }

        /// <summary>
        /// <p>审核检测类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitType")]
        public string HitType{ get; set; }

        /// <summary>
        /// <p>ASR句子的起止时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sentences")]
        public Sentence[] Sentences{ get; set; }

        /// <summary>
        /// <p>切片请求ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }

        /// <summary>
        /// <p>AIGC音频片段审核结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AIGCRecognitionResults")]
        public AIGCRecognitionResult[] AIGCRecognitionResults{ get; set; }

        /// <summary>
        /// <p>命中信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitSnippetInfos")]
        public HitSnippetInfos[] HitSnippetInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HitFlag", this.HitFlag);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Score", this.Score);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "Extra", this.Extra);
            this.SetParamArrayObj(map, prefix + "TextResults.", this.TextResults);
            this.SetParamArrayObj(map, prefix + "MoanResults.", this.MoanResults);
            this.SetParamArrayObj(map, prefix + "LanguageResults.", this.LanguageResults);
            this.SetParamSimple(map, prefix + "SubLabel", this.SubLabel);
            this.SetParamArrayObj(map, prefix + "RecognitionResults.", this.RecognitionResults);
            this.SetParamArrayObj(map, prefix + "SpeakerResults.", this.SpeakerResults);
            this.SetParamArrayObj(map, prefix + "LabelResults.", this.LabelResults);
            this.SetParamArrayObj(map, prefix + "TravelResults.", this.TravelResults);
            this.SetParamSimple(map, prefix + "SubTag", this.SubTag);
            this.SetParamSimple(map, prefix + "SubTagCode", this.SubTagCode);
            this.SetParamSimple(map, prefix + "HitType", this.HitType);
            this.SetParamArrayObj(map, prefix + "Sentences.", this.Sentences);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
            this.SetParamArrayObj(map, prefix + "AIGCRecognitionResults.", this.AIGCRecognitionResults);
            this.SetParamArrayObj(map, prefix + "HitSnippetInfos.", this.HitSnippetInfos);
        }
    }
}

