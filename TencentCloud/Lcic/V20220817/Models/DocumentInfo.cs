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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class DocumentInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文档Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocumentId")]
        public string DocumentId{ get; set; }

        /// <summary>
        /// 文档原址url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocumentUrl")]
        public string DocumentUrl{ get; set; }

        /// <summary>
        /// 文档名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocumentName")]
        public string DocumentName{ get; set; }

        /// <summary>
        /// 文档所有者UserId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public string Owner{ get; set; }

        /// <summary>
        /// 应用Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// 文档权限，0：私有课件 1：公共课件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Permission")]
        public ulong? Permission{ get; set; }

        /// <summary>
        /// 转码结果，无需转码为空，转码成功为结果url，转码失败为错误码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscodeResult")]
        public string TranscodeResult{ get; set; }

        /// <summary>
        /// 转码类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscodeType")]
        public ulong? TranscodeType{ get; set; }

        /// <summary>
        /// 转码进度， 0 - 100 表示（0% - 100%）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscodeProgress")]
        public ulong? TranscodeProgress{ get; set; }

        /// <summary>
        /// 转码状态，0为无需转码，1为正在转码，2为转码失败，3为转码成功
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscodeState")]
        public ulong? TranscodeState{ get; set; }

        /// <summary>
        /// 转码失败后的错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscodeInfo")]
        public string TranscodeInfo{ get; set; }

        /// <summary>
        /// 文档类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocumentType")]
        public string DocumentType{ get; set; }

        /// <summary>
        /// 文档大小，单位：字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocumentSize")]
        public ulong? DocumentSize{ get; set; }

        /// <summary>
        /// 更新的UNIX时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public ulong? UpdateTime{ get; set; }

        /// <summary>
        /// 课件页数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pages")]
        public ulong? Pages{ get; set; }

        /// <summary>
        /// 宽，仅在静态转码的课件有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// 高，仅在静态转码的课件有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public ulong? Height{ get; set; }

        /// <summary>
        /// 封面，仅转码的课件会生成封面
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cover")]
        public string Cover{ get; set; }

        /// <summary>
        /// 课件预览地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Preview")]
        public string Preview{ get; set; }

        /// <summary>
        /// 文档的分辨率
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// 转码后文档的最小分辨率，和创建文档时传入的参数一致。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinScaleResolution")]
        public string MinScaleResolution{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DocumentId", this.DocumentId);
            this.SetParamSimple(map, prefix + "DocumentUrl", this.DocumentUrl);
            this.SetParamSimple(map, prefix + "DocumentName", this.DocumentName);
            this.SetParamSimple(map, prefix + "Owner", this.Owner);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "Permission", this.Permission);
            this.SetParamSimple(map, prefix + "TranscodeResult", this.TranscodeResult);
            this.SetParamSimple(map, prefix + "TranscodeType", this.TranscodeType);
            this.SetParamSimple(map, prefix + "TranscodeProgress", this.TranscodeProgress);
            this.SetParamSimple(map, prefix + "TranscodeState", this.TranscodeState);
            this.SetParamSimple(map, prefix + "TranscodeInfo", this.TranscodeInfo);
            this.SetParamSimple(map, prefix + "DocumentType", this.DocumentType);
            this.SetParamSimple(map, prefix + "DocumentSize", this.DocumentSize);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Pages", this.Pages);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Cover", this.Cover);
            this.SetParamSimple(map, prefix + "Preview", this.Preview);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "MinScaleResolution", this.MinScaleResolution);
        }
    }
}

