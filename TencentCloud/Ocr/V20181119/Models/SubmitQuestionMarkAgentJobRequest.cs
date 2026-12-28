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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class SubmitQuestionMarkAgentJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片/PDF的 Base64 值。要求Base64不超过10M，分辨率建议600*800以上，支持PNG、JPG、JPEG、BMP、PDF格式。图片的 ImageUrl、ImageBase64 必须提供一个，如果都提供，只使用 ImageUrl。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBase64")]
        public string ImageBase64{ get; set; }

        /// <summary>
        /// <p>图片/PDF的 Url 地址。要求图片经Base64编码后不超过10M，分辨率建议600*800以上，支持PNG、JPG、JPEG、BMP、PDF格式。图片下载时间不超过 3 秒。图片存储于腾讯云的 Url 可保障更高的下载速度和稳定性，建议图片存储于腾讯云。非腾讯云存储的 Url 速度和稳定性可能受一定影响。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>不传则默认识别整个PDF，如果识别单页则输入指定页码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PdfPageNumber")]
        public long? PdfPageNumber{ get; set; }

        /// <summary>
        /// <p>表示整张试卷批改需要先切题，默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoolSingleQuestion")]
        [System.Obsolete]
        public bool? BoolSingleQuestion{ get; set; }

        /// <summary>
        /// <p>默认false 表示关闭深度思考  true 表示打开深度思考，更深层次推理分析，速度更慢</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDeepThink")]
        [System.Obsolete]
        public bool? EnableDeepThink{ get; set; }

        /// <summary>
        /// <p>题目信息输出配置（默认快速模式只输出题目外层题目边框坐标、批改答案、手写答案坐标、答案分析、正确答案）</p><p>当key为QuickGradingEnabled value为false表示关闭快速模式（速度会变慢），新增输出手写作答、题干、插图坐标、知识点；<br>当key为StepCorrection value为true表示启用步骤级批改（速度会变慢）；<br>当key为PaperStudentInfo value为true表示需要返回单张试卷维度的个人信息（比如姓名、学号、班级信息）；</p><p><em>备注：可通过ModelType切换模型体验不同模型的<strong>快速模式</strong>，速度都是8s左右，效果各有优劣</em></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuestionConfigMap")]
        public string QuestionConfigMap{ get; set; }

        /// <summary>
        /// <p>【废弃字段】</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferenceAnswer")]
        [System.Obsolete]
        public string ReferenceAnswer{ get; set; }

        /// <summary>
        /// <p>批量base64图片入口，每个base64参考单独ImageBase64参数规则。</p><ol><li>当AssistMarkType为2时，用于提供题目相关的辅助批改图片信息.ImageBase64List.N/ImageUrlList.N来输入含正确解析试卷，最多1张</li><li>当AssistMarkType为0时，ImageBase64List.N/ImageUrlList.N图片会执行多图同时批改逻辑（解决单题跨页场景）</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBase64List")]
        public string[] ImageBase64List{ get; set; }

        /// <summary>
        /// <p>批量ImageUrl图片入口，每个ImageUrl参考单独ImageUrl参数规则。</p><ol><li>当AssistMarkType为2时，用于提供题目相关的辅助批改图片信息.ImageBase64List.N/ImageUrlList.N 来输入含正确解析试卷，最多1张</li><li>当AssistMarkType为1时，ImageBase64List.N/ImageUrlList.N图片会执行多图同时批改逻辑（解决单题跨页场景）</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrlList")]
        public string[] ImageUrlList{ get; set; }

        /// <summary>
        /// <p>辅助批改类型，默认0</p><p>枚举值：</p><ul><li>0： 无辅助批改，直接模型批改</li><li>1： 单题文本辅助批改，配合AnswerAssistMap使用</li><li>2： 整页辅助批改，待批改试卷使用ImageUrl/ImageBase64，答案部分使用ImageBase64List.N/ImageUrlList.N</li><li>3： 答题卡批改模式。支持「答题卡 + 参考试卷（含答案/不含答案）」与「待批改试卷 + 标准答案试卷」多种组合。其中 ImageUrl / ImageBase64 传入参考试卷（支持多页），ImageBase64List.N / ImageUrlList.N 传入答题卡（最多 50 份，每份支持多页）。<strong>该模式当前仅支持按题计费，后续将支持按页计费（按答题卡与参考试卷总页数结算）</strong>。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssistMarkType")]
        public long? AssistMarkType{ get; set; }

        /// <summary>
        /// <p>单题辅助批改文本内容列表，当AssistMarkType为1时生效，用于提供题目相关的辅助文本信息。</p><ol><li>当key为ReferenceAnswer，value可以输入单题的辅助答案文本。</li><li>当key为QuestionAuxStem，value可以输入单题的辅助题干。</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnswerAssistMap")]
        public string AnswerAssistMap{ get; set; }

        /// <summary>
        /// <p>是否开启切边、弯曲矫正、方向矫正，开启则批改之前先做图片前处理，图片url地址返回在查询接口的QuestionInfo-&gt; ReturnImageUrl中,默认为false不开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableImageCrop")]
        public bool? EnableImageCrop{ get; set; }

        /// <summary>
        /// <p>批改模型选择，默认：yuanbao_correction_model</p><p>枚举值：</p><ul><li>yuanbao_correction_model： 快速批改模型平均耗时8s。针对单题跨栏、多栏（≥2栏）排版及子题数超过 30 道的复杂算式场景，耗时约为快速批改模式的 2 倍+。</li><li>youtu_correction_model： 深度批改模型平均耗时12-30s。全场景支持，<strong>精度更高，并且支持题目级置信度返回</strong>。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelType")]
        public string ModelType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageBase64", this.ImageBase64);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "PdfPageNumber", this.PdfPageNumber);
            this.SetParamSimple(map, prefix + "BoolSingleQuestion", this.BoolSingleQuestion);
            this.SetParamSimple(map, prefix + "EnableDeepThink", this.EnableDeepThink);
            this.SetParamSimple(map, prefix + "QuestionConfigMap", this.QuestionConfigMap);
            this.SetParamSimple(map, prefix + "ReferenceAnswer", this.ReferenceAnswer);
            this.SetParamArraySimple(map, prefix + "ImageBase64List.", this.ImageBase64List);
            this.SetParamArraySimple(map, prefix + "ImageUrlList.", this.ImageUrlList);
            this.SetParamSimple(map, prefix + "AssistMarkType", this.AssistMarkType);
            this.SetParamSimple(map, prefix + "AnswerAssistMap", this.AnswerAssistMap);
            this.SetParamSimple(map, prefix + "EnableImageCrop", this.EnableImageCrop);
            this.SetParamSimple(map, prefix + "ModelType", this.ModelType);
        }
    }
}

