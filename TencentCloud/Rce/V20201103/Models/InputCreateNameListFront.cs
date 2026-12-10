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

namespace TencentCloud.Rce.V20201103.Models
{
    using System.Collections.Generic;

    public class InputCreateNameListFront : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>名单名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListName")]
        public string ListName{ get; set; }

        /// <summary>
        /// <p>名单类型 [1 黑名单 2白名单]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListType")]
        public long? ListType{ get; set; }

        /// <summary>
        /// <p>数据类型</p><p>枚举值：</p><ul><li>1： 手机号</li><li>2： qqOpenId</li><li>3： wechatOpenId</li><li>4： ip</li><li>6： idfa</li><li>7： imei</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataType")]
        public long? DataType{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>加密类型[0 无需加密 1 MD5加密 2 SHA256加密]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionType")]
        public long? EncryptionType{ get; set; }

        /// <summary>
        /// <p>场景Code，all_scene代表全部场景</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneCode")]
        public string SceneCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ListName", this.ListName);
            this.SetParamSimple(map, prefix + "ListType", this.ListType);
            this.SetParamSimple(map, prefix + "DataType", this.DataType);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "EncryptionType", this.EncryptionType);
            this.SetParamSimple(map, prefix + "SceneCode", this.SceneCode);
        }
    }
}

