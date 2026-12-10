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

    public class AudioEnhanceConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>音频降噪配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Denoise")]
        public AudioDenoiseConfig Denoise{ get; set; }

        /// <summary>
        /// <p>音频分离配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Separate")]
        public AudioSeparateConfig Separate{ get; set; }

        /// <summary>
        /// <p>音量均衡配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeBalance")]
        public VolumeBalanceConfig VolumeBalance{ get; set; }

        /// <summary>
        /// <p>音频美化配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Beautify")]
        public AudioBeautifyConfig Beautify{ get; set; }

        /// <summary>
        /// <p>音频增强编辑。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioEnhanceEdit")]
        public AudioEnhanceEditConfig AudioEnhanceEdit{ get; set; }

        /// <summary>
        /// <p>音频超分配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioSR")]
        public AudioSRConfig AudioSR{ get; set; }

        /// <summary>
        /// <p>空间音频配置。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpatialAudio")]
        public SpatialAudioConfig SpatialAudio{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Denoise.", this.Denoise);
            this.SetParamObj(map, prefix + "Separate.", this.Separate);
            this.SetParamObj(map, prefix + "VolumeBalance.", this.VolumeBalance);
            this.SetParamObj(map, prefix + "Beautify.", this.Beautify);
            this.SetParamObj(map, prefix + "AudioEnhanceEdit.", this.AudioEnhanceEdit);
            this.SetParamObj(map, prefix + "AudioSR.", this.AudioSR);
            this.SetParamObj(map, prefix + "SpatialAudio.", this.SpatialAudio);
        }
    }
}

