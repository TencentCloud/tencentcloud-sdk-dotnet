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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class DiskKmsInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>生产端云盘ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDiskId")]
        public string SourceDiskId{ get; set; }

        /// <summary>
        /// <p>目标端云盘使用的 KMS ID，只有生产端为加密盘时需要传，不传使用默认 KMS。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetKmsKeyId")]
        public string TargetKmsKeyId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceDiskId", this.SourceDiskId);
            this.SetParamSimple(map, prefix + "TargetKmsKeyId", this.TargetKmsKeyId);
        }
    }
}

