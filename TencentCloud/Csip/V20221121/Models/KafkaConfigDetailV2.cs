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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class KafkaConfigDetailV2 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例名称 如 云镜测试环境</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaName")]
        public string KafkaName{ get; set; }

        /// <summary>
        /// <p>实例ID 如 ckafka-ce80kte5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaId")]
        public string KafkaId{ get; set; }

        /// <summary>
        /// <p>接入方式，1公网域名接入，2支撑环境接入，3其他接入, 4 vpc接入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMethod")]
        public long? AccessMethod{ get; set; }

        /// <summary>
        /// <p>接入地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaAddr")]
        public string KafkaAddr{ get; set; }

        /// <summary>
        /// <p>用户名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>0不用密码，1有密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasPwd")]
        public long? HasPwd{ get; set; }

        /// <summary>
        /// <p>密码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// <p>是否启用SSL</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSSL")]
        public long? EnableSSL{ get; set; }

        /// <summary>
        /// <p>kafka uin</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CkafkaUin")]
        public string CkafkaUin{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>峰值带宽</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandWidth")]
        public long? BandWidth{ get; set; }

        /// <summary>
        /// <p>磁盘容量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// <p>kafka版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KafkaVersion")]
        public string KafkaVersion{ get; set; }

        /// <summary>
        /// <p>vpcid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>投递状态，1：健康，2：告警，3：异常</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public long? InstanceStatus{ get; set; }

        /// <summary>
        /// <p>密码格式类型：0-密文，1-明文</p><p>枚举值：</p><ul><li>0： 密文</li><li>1： 明文</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordType")]
        public long? PasswordType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KafkaName", this.KafkaName);
            this.SetParamSimple(map, prefix + "KafkaId", this.KafkaId);
            this.SetParamSimple(map, prefix + "AccessMethod", this.AccessMethod);
            this.SetParamSimple(map, prefix + "KafkaAddr", this.KafkaAddr);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "HasPwd", this.HasPwd);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "EnableSSL", this.EnableSSL);
            this.SetParamSimple(map, prefix + "CkafkaUin", this.CkafkaUin);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "BandWidth", this.BandWidth);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "KafkaVersion", this.KafkaVersion);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "PasswordType", this.PasswordType);
        }
    }
}

