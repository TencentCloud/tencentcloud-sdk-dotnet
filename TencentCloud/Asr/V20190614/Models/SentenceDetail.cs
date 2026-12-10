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

namespace TencentCloud.Asr.V20190614.Models
{
    using System.Collections.Generic;

    public class SentenceDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>单句最终识别结果</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinalSentence")]
        public string FinalSentence{ get; set; }

        /// <summary>
        /// <p>单句中间识别结果，使用空格拆分为多个词</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SliceSentence")]
        public string SliceSentence{ get; set; }

        /// <summary>
        /// <p>口语转书面语结果，开启该功能才有值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WrittenText")]
        public string WrittenText{ get; set; }

        /// <summary>
        /// <p>单句开始时间（毫秒）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartMs")]
        public long? StartMs{ get; set; }

        /// <summary>
        /// <p>单句结束时间（毫秒）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndMs")]
        public long? EndMs{ get; set; }

        /// <summary>
        /// <p>单句中词个数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WordsNum")]
        public long? WordsNum{ get; set; }

        /// <summary>
        /// <p>单句中词详情</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Words")]
        public SentenceWords[] Words{ get; set; }

        /// <summary>
        /// <p>单句语速，单位：字数/秒</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeechSpeed")]
        public float? SpeechSpeed{ get; set; }

        /// <summary>
        /// <p>声道或说话人 Id（请求中如果设置了 speaker_diarization或者ChannelNum为双声道，可区分说话人或声道）<br>单声道话者分离时不同的值代表不同的说话人； 8k双声道话者分离时speakerId的值为0代表左声道，值为1代表右声道。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerId")]
        public long? SpeakerId{ get; set; }

        /// <summary>
        /// <p>情绪能量值，取值为音量分贝值/10。取值范围：[1,10]。值越高情绪越强烈。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmotionalEnergy")]
        public float? EmotionalEnergy{ get; set; }

        /// <summary>
        /// <p>本句与上一句之间的静音时长（ms）</p><p>枚举值：</p><ul><li>0： 表示无静音间隔</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SilenceTime")]
        public long? SilenceTime{ get; set; }

        /// <summary>
        /// <p>情绪类型（可能为空，有2种情况 1、没有对应资源包；2、情绪跟语音效果相关，如果情绪不够强烈时可能无法识别）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmotionType")]
        public string[] EmotionType{ get; set; }

        /// <summary>
        /// <p>关键词识别结果列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyWordResults")]
        public KeyWordResult[] KeyWordResults{ get; set; }

        /// <summary>
        /// <p>多语言识别类型</p><ul><li>中文    chinese</li><li>英语    english</li><li>日语    japanese</li><li>韩语    korean</li><li>阿拉伯语    arabic</li><li>菲律宾语    filipino</li><li>法语    french</li><li>印地语    hindi</li><li>印尼语    indonesian</li><li>马来语    malay</li><li>葡萄牙语    portugal</li><li>西班牙语    spanish</li><li>泰语    thai</li><li>土耳其语    turkish</li><li>越南语    vietnam</li><li>德语    german</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LangType")]
        public string LangType{ get; set; }

        /// <summary>
        /// <p>说话人角色名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerRoleName")]
        public string SpeakerRoleName{ get; set; }

        /// <summary>
        /// <p>说话人的声纹 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerVoicePrintId")]
        public string SpeakerVoicePrintId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FinalSentence", this.FinalSentence);
            this.SetParamSimple(map, prefix + "SliceSentence", this.SliceSentence);
            this.SetParamSimple(map, prefix + "WrittenText", this.WrittenText);
            this.SetParamSimple(map, prefix + "StartMs", this.StartMs);
            this.SetParamSimple(map, prefix + "EndMs", this.EndMs);
            this.SetParamSimple(map, prefix + "WordsNum", this.WordsNum);
            this.SetParamArrayObj(map, prefix + "Words.", this.Words);
            this.SetParamSimple(map, prefix + "SpeechSpeed", this.SpeechSpeed);
            this.SetParamSimple(map, prefix + "SpeakerId", this.SpeakerId);
            this.SetParamSimple(map, prefix + "EmotionalEnergy", this.EmotionalEnergy);
            this.SetParamSimple(map, prefix + "SilenceTime", this.SilenceTime);
            this.SetParamArraySimple(map, prefix + "EmotionType.", this.EmotionType);
            this.SetParamArrayObj(map, prefix + "KeyWordResults.", this.KeyWordResults);
            this.SetParamSimple(map, prefix + "LangType", this.LangType);
            this.SetParamSimple(map, prefix + "SpeakerRoleName", this.SpeakerRoleName);
            this.SetParamSimple(map, prefix + "SpeakerVoicePrintId", this.SpeakerVoicePrintId);
        }
    }
}

