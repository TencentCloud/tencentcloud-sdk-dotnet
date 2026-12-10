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

    public class CloneViralOutputConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存储模式。</p><p>枚举值：</p><ul><li>Temporary： 临时存储，生成的视频文件不会存储到云点播，可在事件通知中获取到临时访问的 URL，有效期 7 天。</li><li>Permanent： 永久存储，生成的视频文件将存储到云点播，可在事件通知中获取到 FileId。</li></ul><p>默认值：Temporary</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMode")]
        public string StorageMode{ get; set; }

        /// <summary>
        /// <p>输出媒体文件名，最长 64 个字符。缺省由系统指定生成文件名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaName")]
        public string MediaName{ get; set; }

        /// <summary>
        /// <p>分类ID，用于对媒体进行分类管理，可通过 <a href="/document/product/266/7812">创建分类</a> 接口，创建分类，获得分类 ID。<li>默认值：0，表示其他分类。</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassId")]
        public long? ClassId{ get; set; }

        /// <summary>
        /// <p>输出文件的过期时间，超过该时间文件将被删除，默认为永久不过期，格式按照 ISO 8601标准表示，详见 <a href="https://cloud.tencent.com/document/product/266/11732#I">ISO 日期格式说明</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>输出时长，必须为整数；0 表示跟随参考视频。</p><p>单位：秒。</p><p>未传或为 0 时跟随参考视频，非零时 flash 支持 4 至 15 秒、script+pro 支持 4 至 30 秒、motion+pro 支持 4 至 120 秒，且不能超过参考视频时长，负数、小数和超出当前模式档位范围的值均会报参数错误。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public float? Duration{ get; set; }

        /// <summary>
        /// <p>分辨率。 </p><p>入参限制：支持 720P、1080P</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// <p>宽高比。</p><p>入参限制：16:9、4:3、1:1、3:4、9:16、21:9、adaptive。adaptive 仅 pro 支持。为空时按参考视频方向选择。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AspectRatio")]
        public string AspectRatio{ get; set; }

        /// <summary>
        /// <p>模式。</p><p>枚举值：</p><ul><li>pro： 专业版</li><li>flash： 高级版</li></ul><p>默认值：flash</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelTier")]
        public string ModelTier{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StorageMode", this.StorageMode);
            this.SetParamSimple(map, prefix + "MediaName", this.MediaName);
            this.SetParamSimple(map, prefix + "ClassId", this.ClassId);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "AspectRatio", this.AspectRatio);
            this.SetParamSimple(map, prefix + "ModelTier", this.ModelTier);
        }
    }
}

