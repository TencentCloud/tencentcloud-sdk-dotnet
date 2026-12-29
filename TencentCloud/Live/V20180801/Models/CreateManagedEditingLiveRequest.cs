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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class CreateManagedEditingLiveRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>通道ID，这里是待编辑的直播流的源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>各种编辑场景的参考图</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>支持的编辑类型</p><p>枚举值：</p><ul><li>style_transfer： 整体风格迁移</li><li>virtual_tryon： 虚拟试穿</li><li>subject_replacement： 主体替换</li><li>background_replacement： 背景替换</li></ul><p>默认值：style_transfer</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EditingType")]
        public string EditingType{ get; set; }

        /// <summary>
        /// <p>编辑后的结果转推的目的地址</p><p>可以为空，最多支持五个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RtmpUrls")]
        public string[] RtmpUrls{ get; set; }

        /// <summary>
        /// <p>实时编辑模型</p><p>枚举值：</p><ul><li>V-avatar-s2： avatar-s2</li><li>V-avatar-s3： avatar-s3</li></ul><p>默认值：V-avatar-s2</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>待编辑的内容提示词</p><p>仅V-avatar-s3支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>编辑所需要的源图片</p><p>仅V-avatar-s3使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Images")]
        public string[] Images{ get; set; }

        /// <summary>
        /// <p>表示开启提示词增强，平台先增强提示词，再开始编辑。</p><p>枚举值：</p><ul><li>true： 开启提示词增强</li><li>false： 关闭提示词增强</li></ul><p>直接使用传入的 prompt。 省略或 null 时默认为 true； 已使用增强接口返回的 prompt 时，传 false，避免重复增强</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enhance")]
        public bool? Enhance{ get; set; }

        /// <summary>
        /// <p>生成编辑视频的分辨率</p><p>枚举值：</p><ul><li>540p： 仅V-avatar-s2支持</li><li>720p： V-avatar-s2/s3均支持</li><li>1080p： V-avatar-s2/s3均支持</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "EditingType", this.EditingType);
            this.SetParamArraySimple(map, prefix + "RtmpUrls.", this.RtmpUrls);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamArraySimple(map, prefix + "Images.", this.Images);
            this.SetParamSimple(map, prefix + "Enhance", this.Enhance);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
        }
    }
}

