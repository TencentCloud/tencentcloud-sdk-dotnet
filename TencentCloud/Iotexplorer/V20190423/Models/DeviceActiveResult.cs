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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class DeviceActiveResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        [System.Obsolete]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>SN信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sn")]
        public string Sn{ get; set; }

        /// <summary>
        /// <p>设备激活结果（错误码）</p><p>枚举值：</p><ul><li>0： 激活成功</li><li>50011： 系统错误</li><li>50012： 产品不存在</li><li>50013： 设备不存在</li><li>50014： 产品无权限</li><li>50015： 不是音视频产品</li><li>50016： SN格式错误</li><li>50017： 激活码类型错误</li><li>50018： 激活次数限频</li><li>50019： 激活码不足</li><li>50020： SN已暂停</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrCode")]
        public ulong? ErrCode{ get; set; }

        /// <summary>
        /// <p>错误信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrMessage")]
        public string ErrMessage{ get; set; }

        /// <summary>
        /// <p>过期时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public long? ExpireTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamSimple(map, prefix + "Sn", this.Sn);
            this.SetParamSimple(map, prefix + "ErrCode", this.ErrCode);
            this.SetParamSimple(map, prefix + "ErrMessage", this.ErrMessage);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
        }
    }
}

