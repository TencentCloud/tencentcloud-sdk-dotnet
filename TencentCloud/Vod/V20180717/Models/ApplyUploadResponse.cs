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

    public class ApplyUploadResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>存储桶，用于上传接口 URL 的 bucket_name。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageBucket")]
        public string StorageBucket{ get; set; }

        /// <summary>
        /// <p>存储园区，用于上传接口 Host 的 Region。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageRegion")]
        public string StorageRegion{ get; set; }

        /// <summary>
        /// <p>点播会话，用于确认上传接口的参数 VodSessionKey。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodSessionKey")]
        public string VodSessionKey{ get; set; }

        /// <summary>
        /// <p>媒体存储路径，用于上传接口存储媒体的对象键（Key）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediaStoragePath")]
        public string MediaStoragePath{ get; set; }

        /// <summary>
        /// <p>封面存储路径，用于上传接口存储封面的对象键（Key）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverStoragePath")]
        public string CoverStoragePath{ get; set; }

        /// <summary>
        /// <p>临时凭证，用于上传接口的权限验证。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TempCertificate")]
        public TempCertificate TempCertificate{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StorageBucket", this.StorageBucket);
            this.SetParamSimple(map, prefix + "StorageRegion", this.StorageRegion);
            this.SetParamSimple(map, prefix + "VodSessionKey", this.VodSessionKey);
            this.SetParamSimple(map, prefix + "MediaStoragePath", this.MediaStoragePath);
            this.SetParamSimple(map, prefix + "CoverStoragePath", this.CoverStoragePath);
            this.SetParamObj(map, prefix + "TempCertificate.", this.TempCertificate);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

