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

namespace TencentCloud.Tts.V20190823.Models
{
    using System.Collections.Generic;

    public class TextToVoiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>合成语音的源文本，按UTF-8编码统一计算。<br>中文最大支持150个汉字（全角标点符号算一个汉字）；英文最大支持500个字母（半角标点符号算一个字母）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>一次请求对应一个SessionId，会原样返回，建议传入类似于uuid的字符串防止重复。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>音量大小，范围[-10，10]，对应音量大小。默认为0，代表正常音量，值越大音量越高。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Volume")]
        public float? Volume{ get; set; }

        /// <summary>
        /// <p>语速，范围：[-2，6]，分别对应不同语速：<li>-2代表0.6倍</li><li>-1代表0.8倍</li><li>0代表1.0倍（默认）</li><li>1代表1.2倍</li><li>2代表1.5倍</li><li>6代表2.5倍</li>如果需要更细化的语速，可以保留小数点后 2 位，例如0.5/1.25/2.81等。<br>参数值与实际语速转换，可参考<a href="https://sdk-1300466766.cos.ap-shanghai.myqcloud.com/sample/speed_sample.tar.gz">代码示例</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Speed")]
        public float? Speed{ get; set; }

        /// <summary>
        /// <p>项目id，用户自定义，默认为0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// <p>模型类型，1-默认模型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelType")]
        public long? ModelType{ get; set; }

        /// <summary>
        /// <p>音色 ID，包括精品音色、大模型音色与基础版复刻音色。不同音色价格有差异，详情请参见<a href="https://cloud.tencent.com/document/product/1073/34112">购买指南</a>。完整的音色 ID 列表请参见<a href="https://cloud.tencent.com/document/product/1073/92668">音色列表</a>。<br>其中一句话复刻音色请以接口 DescribeVRSTaskStatus 返回的 VoiceType 为准。</p><p>示例说明：</p><ol><li>一句话版声音复刻 1.0（EngineType=WXZL）：固定填 200000000；</li><li>一句话版声音复刻 2.0（EngineType=YTLX_V2）且 VoiceLanguage=1 或 2：固定填 200000400；</li><li>一句话版声音复刻 2.0（EngineType=YTLX_V2）且 VoiceLanguage=3（粤语）：固定填 200000403。</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceType")]
        public long? VoiceType{ get; set; }

        /// <summary>
        /// <p>一句话版声音复刻音色ID，使用一句话版声音复刻音色时需填写。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FastVoiceType")]
        public string FastVoiceType{ get; set; }

        /// <summary>
        /// <p>主语言类型：<li>1-中文（默认）</li><li>2-英文</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryLanguage")]
        public long? PrimaryLanguage{ get; set; }

        /// <summary>
        /// <p>音频采样率：</p><li>24000：24k（部分音色支持，请参见[音色列表](https://cloud.tencent.com/document/product/1073/92668)）</li><li>16000：16k（默认）</li><li>8000：8k</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SampleRate")]
        public ulong? SampleRate{ get; set; }

        /// <summary>
        /// <p>返回音频格式，可取值：wav（默认），mp3，pcm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Codec")]
        public string Codec{ get; set; }

        /// <summary>
        /// <p>是否开启时间戳功能，默认为false。部分超自然音色不支持时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSubtitle")]
        public bool? EnableSubtitle{ get; set; }

        /// <summary>
        /// <p>断句敏感阈值，默认值为：0，取值范围：[0,1,2]。该值越大越不容易断句，模型会更倾向于仅按照标点符号断句。此参数建议不要随意调整，可能会影响合成效果。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentRate")]
        public ulong? SegmentRate{ get; set; }

        /// <summary>
        /// <p>控制合成音频的情感，仅支持多情感音色使用。取值: neutral(中性)、sad(悲伤)、happy(高兴)、angry(生气)、fear(恐惧)、news(新闻)、story(故事)、radio(广播)、poetry(诗歌)、call(客服)、sajiao(撒娇)、disgusted(厌恶)、amaze(震惊)、peaceful(平静)、exciting(兴奋)、aojiao(傲娇)、jieshuo(解说)<br>示例值：neutral</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmotionCategory")]
        public string EmotionCategory{ get; set; }

        /// <summary>
        /// <p>控制合成音频情感程度，取值范围为[50,200],默认为100；只有EmotionCategory不为空时生效；</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmotionIntensity")]
        public long? EmotionIntensity{ get; set; }

        /// <summary>
        /// <p>是否开启LaTeX文本朗读功能，默认为false。<br>注：</p><ul><li>该参数适用于K12教育场景，启用后，会增加一定的时延</li><li>仅支持中文文本中使用LaTeX公式</li><li>仅支持部分超自然大模型2.0音色，详情见<a href="https://cloud.tencent.com/document/product/1073/92668">音色列表</a>。</li><li>公式使用需添加定界符，支持 $...$、$$...$$<br>例：同学们看这道题，$1 + 2 = 3$，这是最基础的加法。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableLatex")]
        public bool? EnableLatex{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "Volume", this.Volume);
            this.SetParamSimple(map, prefix + "Speed", this.Speed);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ModelType", this.ModelType);
            this.SetParamSimple(map, prefix + "VoiceType", this.VoiceType);
            this.SetParamSimple(map, prefix + "FastVoiceType", this.FastVoiceType);
            this.SetParamSimple(map, prefix + "PrimaryLanguage", this.PrimaryLanguage);
            this.SetParamSimple(map, prefix + "SampleRate", this.SampleRate);
            this.SetParamSimple(map, prefix + "Codec", this.Codec);
            this.SetParamSimple(map, prefix + "EnableSubtitle", this.EnableSubtitle);
            this.SetParamSimple(map, prefix + "SegmentRate", this.SegmentRate);
            this.SetParamSimple(map, prefix + "EmotionCategory", this.EmotionCategory);
            this.SetParamSimple(map, prefix + "EmotionIntensity", this.EmotionIntensity);
            this.SetParamSimple(map, prefix + "EnableLatex", this.EnableLatex);
        }
    }
}

