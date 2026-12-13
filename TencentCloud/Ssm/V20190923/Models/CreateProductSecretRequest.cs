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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class CreateProductSecretRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>凭据名称，同一region内不可重复，最长128字节，使用字母、数字或者 - _ 的组合，第一个字符必须为字母或者数字。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>创建的云产品账号名称。</p><p>入参限制：以字母开头，只能包含字母、数字和下划线；长度不能超过对应云产品账号名的最大长度，并需为轮转账号名预留 _r 后缀所占的 2 个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserNamePrefix")]
        public string UserNamePrefix{ get; set; }

        /// <summary>
        /// <p>凭据所绑定的云产品名称，如Mysql，可以通过DescribeSupportedProducts接口获取所支持的云产品名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// <p>云产品实例ID。</p><p>取值参考：</p><ul><li>DescribeInstanceInfo</li><li><a href="https://cloud.tencent.com/document/api/240/35769">DescribeDBInstances</a></li><li><a href="https://cloud.tencent.com/document/api/239/20018">DescribeInstances</a></li><li>DescribeInstances</li></ul><p>实例ID为凭据所绑定云产品的实例ID，请通过对应云产品的实例查询接口获取；PostgreSQL、TDSQL-C 等产品可在对应产品的控制台实例列表中查看。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>账号的域名，IP形式，支持填入%。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domains")]
        public string[] Domains{ get; set; }

        /// <summary>
        /// <p>将凭据与云产品实例绑定时，需要授予的权限列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivilegesList")]
        public ProductPrivilegeUnit[] PrivilegesList{ get; set; }

        /// <summary>
        /// <p>描述信息，用于详细描述用途等，最大支持2048字节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>指定对凭据进行加密的KMS CMK。<br>如果为空则表示使用Secrets Manager为您默认创建的CMK进行加密。<br>您也可以指定在同region 下自行创建的KMS CMK进行加密。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyId")]
        public string KmsKeyId{ get; set; }

        /// <summary>
        /// <p>标签列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>用户自定义的开始轮转时间，格式：2006-01-02 15:04:05。<br>当EnableRotation为True时，此参数必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationBeginTime")]
        public string RotationBeginTime{ get; set; }

        /// <summary>
        /// <p>是否开启轮转<br>True -- 开启<br>False -- 不开启<br>如果不指定，默认为False。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRotation")]
        public bool? EnableRotation{ get; set; }

        /// <summary>
        /// <p>轮转周期，以天为单位，默认为1天。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationFrequency")]
        public long? RotationFrequency{ get; set; }

        /// <summary>
        /// <p>KMS的独享集群的ID。当KmsKeyId为空,并且用户的KMS存在有效的HsmClusterId时有效。</p><p>取值参考：DescribeClusters</p><p>可通过云加密机服务的 DescribeClusters 接口查询集群列表获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsHsmClusterId")]
        public string KmsHsmClusterId{ get; set; }

        /// <summary>
        /// <p>账户备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountRemark")]
        public string AccountRemark{ get; set; }

        /// <summary>
        /// <p>数据库账号类型，目前仅在创建sqlserver凭据场景会使用到，仅支持L3</p><p>枚举值：</p><ul><li>L3： 普通权限账号</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountType")]
        public string AccountType{ get; set; }

        /// <summary>
        /// <p>凭据加密类型</p><p>枚举值：</p><ul><li>0： KMS 密钥</li><li>1： 软件密钥</li></ul><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptType")]
        public ulong? EncryptType{ get; set; }

        /// <summary>
        /// <p>创建的凭据所属腾讯云主账号 UIN。</p><p>参数格式：十进制主账号 UIN 字符串。</p><p>不传或传入当前账号 UIN 时，在当前账号下创建凭据；为其他账号创建凭据时，需满足相应的账号关系、角色和权限要求。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "UserNamePrefix", this.UserNamePrefix);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamArraySimple(map, prefix + "Domains.", this.Domains);
            this.SetParamArrayObj(map, prefix + "PrivilegesList.", this.PrivilegesList);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "KmsKeyId", this.KmsKeyId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "RotationBeginTime", this.RotationBeginTime);
            this.SetParamSimple(map, prefix + "EnableRotation", this.EnableRotation);
            this.SetParamSimple(map, prefix + "RotationFrequency", this.RotationFrequency);
            this.SetParamSimple(map, prefix + "KmsHsmClusterId", this.KmsHsmClusterId);
            this.SetParamSimple(map, prefix + "AccountRemark", this.AccountRemark);
            this.SetParamSimple(map, prefix + "AccountType", this.AccountType);
            this.SetParamSimple(map, prefix + "EncryptType", this.EncryptType);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
        }
    }
}

