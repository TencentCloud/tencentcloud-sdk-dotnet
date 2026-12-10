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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class Coefficient : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>缓存命中输入积分系数。</p><p>用于 provider prompt cache 命中的输入 token。</p><p>取值范围：[0, 5000]</p><p>默认值：3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputCachedCoefficient")]
        public float? InputCachedCoefficient{ get; set; }

        /// <summary>
        /// <p>缓存创建积分系数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputCacheCreationCoefficient")]
        public float? InputCacheCreationCoefficient{ get; set; }

        /// <summary>
        /// <p>输入积分系数。</p><p>取值范围：[1, 5000]</p><p>默认值：25</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputCoefficient")]
        public float? InputCoefficient{ get; set; }

        /// <summary>
        /// <p>输出积分系数。</p><p>取值范围：[1, 5000]</p><p>默认值：100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputCoefficient")]
        public float? OutputCoefficient{ get; set; }

        /// <summary>
        /// <p>输入图片系数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputImageCoefficient")]
        public float? InputImageCoefficient{ get; set; }

        /// <summary>
        /// <p>输入视频每秒系数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputVideoSecondCoefficient")]
        public float? InputVideoSecondCoefficient{ get; set; }

        /// <summary>
        /// <p>输出视频每秒系数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputVideoSecondCoefficient")]
        public float? OutputVideoSecondCoefficient{ get; set; }

        /// <summary>
        /// <p>输出图片系数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputImageCoefficient")]
        public float? OutputImageCoefficient{ get; set; }

        /// <summary>
        /// <p>Realtime 音频输入积分系数，单位为积分/百万音频 Token。</p><p>取值范围：[0, 5000]</p><p>默认值：80</p><p>仅 Capability=realtime 支持，最多 6 位小数。修改时未提供此字段则保留旧值；0 表示零价，不接受 null。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputAudioTokenCoefficient")]
        public float? InputAudioTokenCoefficient{ get; set; }

        /// <summary>
        /// <p>Realtime 音频缓存命中输入积分系数，单位为积分/百万音频 Token。</p><p>取值范围：[0, 5000]</p><p>默认值：5</p><p>仅 Capability=realtime 支持，最多 6 位小数。修改时未提供此字段则保留旧值；0 表示零价，不接受 null。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputCachedAudioTokenCoefficient")]
        public float? InputCachedAudioTokenCoefficient{ get; set; }

        /// <summary>
        /// <p>Realtime 图像输入积分系数，单位为积分/百万图像 Token。</p><p>取值范围：[0, 5000]</p><p>默认值：12.5</p><p>仅 Capability=realtime 支持，最多 6 位小数。修改时未提供此字段则保留旧值；0 表示零价，不接受 null。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputImageTokenCoefficient")]
        public float? InputImageTokenCoefficient{ get; set; }

        /// <summary>
        /// <p>Realtime 图像缓存命中输入积分系数，单位为积分/百万图像 Token。</p><p>取值范围：[0, 5000]</p><p>默认值：5</p><p>仅 Capability=realtime 支持，最多 6 位小数。修改时未提供此字段则保留旧值；0 表示零价，不接受 null。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputCachedImageTokenCoefficient")]
        public float? InputCachedImageTokenCoefficient{ get; set; }

        /// <summary>
        /// <p>Realtime 音频输出积分系数，单位为积分/百万音频 Token。</p><p>取值范围：[0, 5000]</p><p>默认值：300</p><p>仅 Capability=realtime 支持，最多 6 位小数。修改时未提供此字段则保留旧值；0 表示零价，不接受 null。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputAudioTokenCoefficient")]
        public float? OutputAudioTokenCoefficient{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InputCachedCoefficient", this.InputCachedCoefficient);
            this.SetParamSimple(map, prefix + "InputCacheCreationCoefficient", this.InputCacheCreationCoefficient);
            this.SetParamSimple(map, prefix + "InputCoefficient", this.InputCoefficient);
            this.SetParamSimple(map, prefix + "OutputCoefficient", this.OutputCoefficient);
            this.SetParamSimple(map, prefix + "InputImageCoefficient", this.InputImageCoefficient);
            this.SetParamSimple(map, prefix + "InputVideoSecondCoefficient", this.InputVideoSecondCoefficient);
            this.SetParamSimple(map, prefix + "OutputVideoSecondCoefficient", this.OutputVideoSecondCoefficient);
            this.SetParamSimple(map, prefix + "OutputImageCoefficient", this.OutputImageCoefficient);
            this.SetParamSimple(map, prefix + "InputAudioTokenCoefficient", this.InputAudioTokenCoefficient);
            this.SetParamSimple(map, prefix + "InputCachedAudioTokenCoefficient", this.InputCachedAudioTokenCoefficient);
            this.SetParamSimple(map, prefix + "InputImageTokenCoefficient", this.InputImageTokenCoefficient);
            this.SetParamSimple(map, prefix + "InputCachedImageTokenCoefficient", this.InputCachedImageTokenCoefficient);
            this.SetParamSimple(map, prefix + "OutputAudioTokenCoefficient", this.OutputAudioTokenCoefficient);
        }
    }
}

